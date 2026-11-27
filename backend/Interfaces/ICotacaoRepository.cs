using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConversorDeMoedas.Api.Clients;
using ConversorDeMoedas.Api.Models;

namespace ConversorDeMoedas.Api.Interfaces
{
    public interface ICotacaoRepository
    {
        Task AdicionarAsync(Cotacao cotacao);
        Task<Cotacao?> ObterUltimaAsync(string origem, string destino);
        Task<IReadOnlyList<Cotacao>> ObterHistoricoAsync(string origem, string destino, DateTime de, DateTime ate);
        Task AdicionarVariosAsync(IEnumerable<Cotacao> cotacoes);
    }
}