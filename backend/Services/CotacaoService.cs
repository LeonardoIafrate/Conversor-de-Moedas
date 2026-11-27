using ConversorDeMoedas.Api.Dtos;
using ConversorDeMoedas.Api.Interfaces;
using ConversorDeMoedas.Api.Mappers;
using Microsoft.Extensions.Caching.Memory;

namespace ConversorDeMoedas.Api.Services;

public class CotacaoService(
    IAwesomeApiClient client,
    ICotacaoRepository repository,
    IMemoryCache cache,
    ILogger<CotacaoService> logger
) : ICotacaoService
{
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

        if(cache.TryGetValue(chave, out CotacaoResponseDto? emCache))
            return emCache;

        try
        {
            var dto = await client.ObterCotacaoAtualAsync(origem, destino);
            if (dto is null) return null;

            var cotacao = dto.ToEntity(origem, destino);
            await repository.AdicionarAsync(cotacao);

            var resposta = cotacao.ToDto();
            cache.Set(chave, resposta, TimeSpan.FromMinutes(5));
            return resposta;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            logger.LogWarning(ex, "Falha ao consultar {Origem}-{Destino}", origem, destino);
            var ultima = await repository.ObterUltimaAsync(origem, destino);
            return ultima?.ToDto();
        }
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

        try
        {
            var daApi = await client.ObterCotacoesAsync(lista);

            // Guarda no histórico (todas as cotações são em relação ao BRL)
            await repository.AdicionarVariosAsync(daApi.Select(d => d.ToEntity(d.Code, "BRL")));

            var resposta = daApi
                .Select(d => d.ToCotacaoAtualDto())
                .OrderBy(c => c.Moeda)
                .ToList();

            cache.Set(chave, resposta, TimeSpan.FromMinutes(1));
            return resposta;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            logger.LogWarning(ex, "Falha ao consultar as cotações {Moedas}", string.Join(",", lista));

            // Reserva: a última cotação salva de cada moeda (sem variação, que não é guardada)
            var resposta = new List<CotacaoAtualDto>();
            foreach (var moeda in lista)
            {
                var ultima = await repository.ObterUltimaAsync(moeda, "BRL");
                if (ultima is not null)
                    resposta.Add(ultima.ToCotacaoAtual());
            }
            return resposta;
        }
    }

    public async Task<IReadOnlyList<CotacaoResponseDto>> ObterHistoricoAsync(string origem, string destino, int dias)
    {
        origem = origem.ToUpperInvariant();
        destino = destino.ToUpperInvariant();
        var chave = $"historico:{origem}-{destino}-{dias}";

        if (cache.TryGetValue(chave, out IReadOnlyList<CotacaoResponseDto>?emCache) && emCache is not null)
            return emCache;

        try
        {
            var daApi = await client.ObterHistoricoAsync(origem, destino, dias);
            if(daApi.Count > 0)
            {
                var resposta = daApi
                    .Select(d => d.ToEntity(origem, destino).ToDto())
                    .OrderBy(c => c.DataConsulta)
                    .ToList();

                cache.Set(chave, resposta, TimeSpan.FromMinutes(30));
                return resposta;
            }
        }
        catch(Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            logger.LogWarning(ex, "Falha ao buscar histórico {Origem}-{Destino}", origem, destino);
        }

        var ate = DateTime.UtcNow;
        var doBanco = await repository.ObterHistoricoAsync(origem, destino, ate.AddDays(-dias), ate);
        return doBanco.Select(c => c.ToDto()).ToList();
    }

    
}