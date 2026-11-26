using backend.Dtos;

namespace backend.Interfaces;
public interface IAwesomeApiClient
{
    Task<AwesomeApiCotacaoDto?> ObterCotacaoAtualAsync(string origem, string destino);
    Task<IReadOnlyList<AwesomeApiCotacaoDto>> ObterHistoricoAsync(string origem, string destino, int dias);
}
