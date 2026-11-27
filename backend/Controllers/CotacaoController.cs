using ConversorDeMoedas.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ConversorDeMoedas.Api.Controllers;

[ApiController]
[Route("api/cotacoes")]
public class CotacaoController(ICotacaoService service) : ControllerBase
{
    [HttpGet("{origem}/{destino}")]
    public async Task<IActionResult> Obter(string origem, string destino)
    {
        if(!MoedaValida(origem) || !MoedaValida(destino))
            return BadRequest("Use códigos de 3 letras, ex: USD, BRL.");

        var cotacao = await service.ObterCotacaoAsync(origem, destino);
        return cotacao is null ? NotFound() : Ok(cotacao);
    }

    [HttpGet("converter")]
    public async Task<IActionResult> Converter([FromQuery] string de, [FromQuery] string para, [FromQuery] decimal valor)
    {
        if (!MoedaValida(de) || !MoedaValida(para))
            return BadRequest("Use códigos de 3 letras, ex: USD, BRL.");
        
        if(valor <= 0)
            return BadRequest("O valor deve ser maior que zero.");

        var resultado = await service.ConverterAsync(de, para, valor);
        return resultado is null ? NotFound() : Ok(resultado);
    }

    [HttpGet("{origem}/{destino}/historico")]
    public async Task<IActionResult> Historico(string origem, string destino, [FromQuery] int dias = 7)
    {
        if (!MoedaValida(origem) || !MoedaValida(destino))
            return BadRequest("Use o código de 3 letras, ex: USD, BRL.");

        if (dias is < 1 or >30)
            return BadRequest("Informe entre 1 e 30 dias.");

        return Ok(await service.ObterHistoricoAsync(origem, destino, dias));
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string moedas)
    {
        var lista = moedas.Split(",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if(lista.Length is 0 or > 30)
            return BadRequest("Informe de 1 a 20 moedas, ex: ? moedas=USD,EUR.");

        if(lista.Any(m => !MoedaValida(m)))
            return BadRequest("Use códigos de 3 letras, ex: USD, BRL.");

        return Ok(await service.ObterCotacoesAtuaisAsync(lista));
    }

    private static bool MoedaValida(string m) => m.Length == 3 && m.All(char.IsLetter);
}
