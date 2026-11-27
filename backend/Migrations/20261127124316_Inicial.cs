using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConversorDeMoedas.Api.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cotacao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MoedaOrigem = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false),
                    MoedaDestino = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false),
                    Valor = table.Column<decimal>(type: "TEXT", precision: 18, scale: 8, nullable: false),
                    DataConsulta = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cotacao", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cotacao_MoedaOrigem_MoedaDestino_DataConsulta",
                table: "Cotacao",
                columns: new[] { "MoedaOrigem", "MoedaDestino", "DataConsulta" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cotacao");
        }
    }
}
