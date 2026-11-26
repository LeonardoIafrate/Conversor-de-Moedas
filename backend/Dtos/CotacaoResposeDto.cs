namespace ConversorDeMoedas.Api.Dtos;

public record CotacaoResponseDto(
    string MoedaOrigem,
    string MoedaDestino,
    decimal valor,
    DateTime DataConsulta
);
