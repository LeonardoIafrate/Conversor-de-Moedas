using ConversorDeMoedas.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConversorDeMoedas.Api.Data.Configurations
{
    public class CotacaoConfiguration : IEntityTypeConfiguration<Cotacao>
    {
        public void Configure(EntityTypeBuilder<Cotacao> builder)
        {
            builder.ToTable("Cotacao");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.MoedaOrigem)
                   .IsRequired()
                   .HasMaxLength(3);

            builder.Property(c => c.MoedaDestino)
                   .IsRequired()
                   .HasMaxLength(3);

            builder.Property(c => c.Valor)
                   .IsRequired()
                   .HasPrecision(18,8);

            builder.HasIndex(c => new { c.MoedaOrigem, c.MoedaDestino, c.DataConsulta});
        }
    }
}