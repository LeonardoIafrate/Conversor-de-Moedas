using ConversorDeMoedas.Api.Dtos;
using ConversorDeMoedas.Api.Interfaces;

namespace ConversorDeMoedas.Api.Clients
{
    public class AwesomeApiClient(HttpClient http) : IAwesomeApiClient
    {
        public async Task<AwesomeApiCotacaoDto?> ObterCotacaoAtualAsync(string origem, string destino)
        {
            var resposta = await http.GetFromJsonAsync<Dictionary<string, AwesomeApiCotacaoDto>>($"json/last/{origem}-{destino}");

            return resposta?.GetValueOrDefault($"{origem}{destino}");
        }

        public async Task<IReadOnlyList<AwesomeApiCotacaoDto>> ObterHistoricoAsync(string origem, string destino, int dias)
        {
            var resposta = await http.GetFromJsonAsync<List<AwesomeApiCotacaoDto>>($"json/daily/{origem}-{destino}/{dias}");

            return resposta ?? [];
        }

        public async Task<IReadOnlyList<AwesomeApiCotacaoDto>> ObterCotacoesAsync(IEnumerable<string> moedas)
        {
            var pares = string.Join(",", moedas.Select(m => $"{m}-BRL"));
            var resposta = await http.GetFromJsonAsync<Dictionary<string, AwesomeApiCotacaoDto>>($"json/last/{pares}");
        
            return resposta?.Values.ToList() ?? [];
        }
    }
}