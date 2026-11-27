namespace ConversorDeMoedas.Api.Dtos;

public record CotacaoAtualDto(
    string Moeda,
    decimal Valor,
    decimal Variacao,
    DateTime DataConsulta
);