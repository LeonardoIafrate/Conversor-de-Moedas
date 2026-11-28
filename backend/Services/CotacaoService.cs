using System.Net;
using ConversorDeMoedas.Api.Dtos;
using ConversorDeMoedas.Api.Interfaces;
using ConversorDeMoedas.Api.Mappers;
using Microsoft.Extensions.Caching.Memory;

namespace ConversorDeMoedas.Api.Services;

/// <summary>
/// Ordem de busca em todos os métodos:
/// cache "fresco" → trava do 429 → AwesomeAPI → último resultado bom (cache longo) → banco.
/// </summary>
public class CotacaoService(
    IAwesomeApiClient client,
    ICotacaoRepository repository,
    IMemoryCache cache,
    ILogger<CotacaoService> logger
) : ICotacaoService
{
    // Quando a AwesomeAPI responde 429, paramos de chamá-la por um tempo.
    private const string Trava = "awesomeapi:bloqueada";
    private static readonly TimeSpan TempoTrava = TimeSpan.FromMinutes(2);

    // Cópia de reserva do último resultado bom (tem variação e todas as moedas).
    private static readonly TimeSpan TempoReserva = TimeSpan.FromHours(6);

    private bool ApiBloqueada => cache.TryGetValue(Trava, out _);

    private static bool FalhaDaApi(Exception ex) =>
        ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException;

    /// <summary>Loga a falha e, se for 429, ativa a trava.</summary>
    private void RegistrarFalha(Exception ex, string operacao)
    {
        if (ex is HttpRequestException { StatusCode: HttpStatusCode.TooManyRequests })
        {
            cache.Set(Trava, true, TempoTrava);
            logger.LogWarning("AwesomeAPI limitou as requisições (429) em {Operacao}. Pausando por {Minutos} minutos.",
                operacao, TempoTrava.TotalMinutes);
            return;
        }

        logger.LogWarning(ex, "Falha ao consultar a AwesomeAPI em {Operacao}", operacao);
    }

    private void GuardarNoCache<T>(string chave, T resposta, TimeSpan validade)
    {
        cache.Set(chave, resposta, validade);
        cache.Set($"{chave}:ultima", resposta, TempoReserva);
    }

    public async Task<ConversaoResponseDto?> ConverterAsync(string origem, string destino, decimal valor)
    {
        var cotacao = await ObterCotacaoAsync(origem, destino);
        if (cotacao is null) return null;

        return new ConversaoResponseDto(
            cotacao.MoedaOrigem, cotacao.MoedaDestino, 
            valor, Math.Round(valor * cotacao.Valor, 8),
            cotacao.Valor, cotacao.DataConsulta);
    }

    public async Task<CotacaoResponseDto?> ObterCotacaoAsync(string origem, string destino)
    {
        origem = origem.ToUpperInvariant();
        destino = destino.ToUpperInvariant();
        var chave = $"cotacao:{origem}-{destino}";

        if (cache.TryGetValue(chave, out CotacaoResponseDto? emCache))
            return emCache;

        if (!ApiBloqueada)
        {
            try
            {
                var dto = await client.ObterCotacaoAtualAsync(origem, destino);
                if (dto is null) return null;

                var cotacao = dto.ToEntity(origem, destino);
                await repository.AdicionarAsync(cotacao);

                var resposta = cotacao.ToDto();
                GuardarNoCache(chave, resposta, TimeSpan.FromMinutes(5));
                return resposta;
            }
            catch (Exception ex) when (FalhaDaApi(ex))
            {
                RegistrarFalha(ex, $"cotação {origem}-{destino}");
            }
        }

        // Reserva 1: último resultado bom em memória
        if (cache.TryGetValue($"{chave}:ultima", out CotacaoResponseDto? reserva) && reserva is not null)
            return reserva;

        // Reserva 2: última cotação salva no banco
        var ultima = await repository.ObterUltimaAsync(origem, destino);
        return ultima?.ToDto();
    }

    public async Task<IReadOnlyList<CotacaoAtualDto>> ObterCotacoesAtuaisAsync(IEnumerable<string> moedas)
    {
        // Normaliza: maiúsculas, sem repetidas, sem BRL (BRL-BRL não existe na AwesomeAPI)
        // e em ordem, para que "usd,eur" e "EUR,USD" usem a mesma chave de cache.
        var lista = moedas
            .Select(m => m.ToUpperInvariant())
            .Where(m => m != "BRL")
            .Distinct()
            .Order()
            .ToList();

        if (lista.Count == 0)
            return [];

        var chave = $"cotacoes:{string.Join(",", lista)}";

        if (cache.TryGetValue(chave, out IReadOnlyList<CotacaoAtualDto>? emCache) && emCache is not null)
            return emCache;

        if (!ApiBloqueada)
        {
            try
            {
                var daApi = await client.ObterCotacoesAsync(lista);

                // Guarda no histórico (todas as cotações são em relação ao BRL)
                await repository.AdicionarVariosAsync(daApi.Select(d => d.ToEntity(d.Code, "BRL")));

                IReadOnlyList<CotacaoAtualDto> resposta = daApi
                    .Select(d => d.ToCotacaoAtualDto())
                    .OrderBy(c => c.Moeda)
                    .ToList();

                GuardarNoCache(chave, resposta, TimeSpan.FromMinutes(5));
                return resposta;
            }
            catch (Exception ex) when (FalhaDaApi(ex))
            {
                RegistrarFalha(ex, $"cotações {string.Join(",", lista)}");
            }
        }

        // Reserva 1: último lote bom em memória (com variação e todas as moedas)
        if (cache.TryGetValue($"{chave}:ultima", out IReadOnlyList<CotacaoAtualDto>? reserva) && reserva is not null)
            return reserva;

        // Reserva 2: a última cotação salva de cada moeda (sem variação, que não é guardada)
        var doBanco = new List<CotacaoAtualDto>();
        foreach (var moeda in lista)
        {
            var ultima = await repository.ObterUltimaAsync(moeda, "BRL");
            if (ultima is not null)
                doBanco.Add(ultima.ToCotacaoAtual());
        }
        return doBanco;
    }

    public async Task<IReadOnlyList<CotacaoResponseDto>> ObterHistoricoAsync(string origem, string destino, int dias)
    {
        origem = origem.ToUpperInvariant();
        destino = destino.ToUpperInvariant();
        var chave = $"historico:{origem}-{destino}-{dias}";

        if (cache.TryGetValue(chave, out IReadOnlyList<CotacaoResponseDto>? emCache) && emCache is not null)
            return emCache;

        if (!ApiBloqueada)
        {
            try
            {
                var daApi = await client.ObterHistoricoAsync(origem, destino, dias);
                if (daApi.Count > 0)
                {
                    IReadOnlyList<CotacaoResponseDto> resposta = daApi
                        .Select(d => d.ToEntity(origem, destino).ToDto())
                        .OrderBy(c => c.DataConsulta)
                        .ToList();

                    // O fechamento diário muda pouco: 6 horas de cache evitam chamadas repetidas.
                    GuardarNoCache(chave, resposta, TimeSpan.FromHours(6));
                    return resposta;
                }
            }
            catch (Exception ex) when (FalhaDaApi(ex))
            {
                RegistrarFalha(ex, $"histórico {origem}-{destino}");
            }
        }

        // Reserva 1: último histórico bom em memória
        if (cache.TryGetValue($"{chave}:ultima", out IReadOnlyList<CotacaoResponseDto>? reserva) && reserva is not null)
            return reserva;

        // Reserva 2: o que já está salvo no banco
        var ate = DateTime.UtcNow;
        var doBanco = await repository.ObterHistoricoAsync(origem, destino, ate.AddDays(-dias), ate);
        return doBanco.Select(c => c.ToDto()).ToList();
    }
}
