using ConversorDeMoedas.Api.Interfaces;
using ConversorDeMoedas.Api.Data;
using ConversorDeMoedas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ConversorDeMoedas.Api.Repository
{
    public class CotacaoRepository(AppDbContext contexto) : ICotacaoRepository
    {

        public async Task AdicionarAsync(Cotacao cotacao)
        {
            contexto.Cotacoes.Add(cotacao);
            await contexto.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<Cotacao>> ObterHistoricoAsync(string origem, string destino, DateTime de, DateTime ate) =>
            await contexto.Cotacoes
                .AsNoTracking()
                .Where(c => c.MoedaOrigem == origem && c.MoedaDestino == destino && c.DataConsulta >= de && c.DataConsulta <= ate)
                .OrderBy(c => c.DataConsulta)
                .ToListAsync();

        public Task<Cotacao?> ObterUltimaAsync(string origem, string destino) =>
            contexto.Cotacoes
                .AsNoTracking()
                .Where(c => c.MoedaOrigem == origem && c.MoedaDestino == destino)
                .OrderByDescending(c => c.DataConsulta)
                .FirstOrDefaultAsync();

        public async Task AdicionarVariosAsync(IEnumerable<Cotacao> cotacoes)
        {
            contexto.Cotacoes.AddRange(cotacoes);
            await contexto.SaveChangesAsync();
        }
    }
}