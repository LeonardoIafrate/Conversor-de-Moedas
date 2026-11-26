using System.Globalization;
using ConversorDeMoedas.Api.Dtos;
using ConversorDeMoedas.Api.Models;

namespace ConversorDeMoedas.Api.Mappers;

public static class CotacaoMapper
{
    public static Cotacao ToEntity(this AwesomeApiCotacaoDto dto, string origem, string destino) => new()
    {
      MoedaOrigem = origem,
      MoedaDestino = destino,
      Valor = decimal.Parse(dto.Bid, CultureInfo.InvariantCulture),
      DataConsulta = DateTimeOffset.FromUnixTimeSeconds(long.Parse(dto.Timestamp)).UtcDateTime  
    };

    public static CotacaoResponseDto ToDto(this Cotacao c) =>
        new(c.MoedaOrigem, c.MoedaDestino, c.Valor, c.DataConsulta);
}