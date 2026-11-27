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

    public static CotacaoAtualDto ToCotacaoAtualDto(this AwesomeApiCotacaoDto dto) => new(
      Moeda: dto.Code,
      Valor: decimal.Parse(dto.Bid, CultureInfo.InvariantCulture),
      Variacao: decimal.Parse(dto.PctChange ?? "0", CultureInfo.InvariantCulture),
      DataConsulta: DateTimeOffset.FromUnixTimeSeconds(long.Parse(dto.Timestamp)).UtcDateTime);

    public static CotacaoAtualDto ToCotacaoAtual(this Cotacao c) => 
      new(c.MoedaOrigem, c.Valor, 0m, c.DataConsulta);

}