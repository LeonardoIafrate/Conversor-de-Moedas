using ConversorDeMoedas.Api.Dtos;

namespace ConversorDeMoedas.Api.Interfaces;
public interface IAwesomeApiClient
{
    Task<AwesomeApiCotacaoDto?> ObterCotacaoAtualAsync(string origem, string destino);
    Task<IReadOnlyList<AwesomeApiCotacaoDto>> ObterHistoricoAsync(string origem, string destino, int dias);
    Task<IReadOnlyList<AwesomeApiCotacaoDto>>ObterCotacoesAsync(IEnumerable<string> moedas);
}
