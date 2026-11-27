using System.Text.Json.Serialization;

namespace ConversorDeMoedas.Api.Dtos;
public record AwesomeApiCotacaoDto(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("codein")] string CodeIn,
    [property: JsonPropertyName("bid")] string Bid,
    [property: JsonPropertyName("timestamp")] string Timestamp,
    [property: JsonPropertyName("pctChange")] string? PctChange
);
