namespace backend.Dtos;

public record ConversaoResponseDto(
    string MoedaOrigem,
    string MoedaDestino,
    decimal ValorOriginal,
    decimal ValorConvertido,
    decimal Taxa,
    DateTime DataCotacao
);