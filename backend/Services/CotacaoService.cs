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