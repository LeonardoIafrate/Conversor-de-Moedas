using ConversorDeMoedas.Api.Dtos;

namespace ConversorDeMoedas.Api.Interfaces;
public interface ICotacaoService
{
    Task<CotacaoResponseDto?> ObterCotacaoAsync(string origem, string destino);
    Task<ConversaoResponseDto?> ConverterAsync(string origem, string destino, decimal valor);
    Task<IReadOnlyList<CotacaoResponseDto>> ObterHistoricoAsync(string origem, string destino, int dias);
    Task<IReadOnlyList<CotacaoAtualDto>> ObterCotacoesAtuaisAsync(IEnumerable<string> moedas);
}
