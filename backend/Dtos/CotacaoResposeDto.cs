namespace ConversorDeMoedas.Api.Dtos;

public record CotacaoResponseDto(
    string MoedaOrigem,
    string MoedaDestino,
    decimal Valor,
    DateTime DataConsulta
);
