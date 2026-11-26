namespace backend.Dtos;

public record CotacaoResposeDto(
    string MoedaOrigem,
    string MoedaDestino,
    decimal valor
);
