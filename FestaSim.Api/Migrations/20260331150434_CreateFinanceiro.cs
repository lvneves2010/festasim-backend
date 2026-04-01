using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FestaSim.Api.Migrations
{
    /// <inheritdoc />
    public partial class CreateFinanceiro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categorias_financeiras",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    evento_id = table.Column<int>(type: "integer", nullable: false),
                    nome = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias_financeiras", x => x.id);
                    table.ForeignKey(
                        name: "FK_categorias_financeiras_eventos_evento_id",
                        column: x => x.evento_id,
                        principalTable: "eventos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "itens_financeiros",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    evento_id = table.Column<int>(type: "integer", nullable: false),
                    categoria_id = table.Column<int>(type: "integer", nullable: false),
                    descricao = table.Column<string>(type: "text", nullable: false),
                    valor_previsto = table.Column<decimal>(type: "numeric", nullable: false),
                    valor_pago = table.Column<decimal>(type: "numeric", nullable: true),
                    data_pagamento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_itens_financeiros", x => x.id);
                    table.ForeignKey(
                        name: "FK_itens_financeiros_categorias_financeiras_categoria_id",
                        column: x => x.categoria_id,
                        principalTable: "categorias_financeiras",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_itens_financeiros_eventos_evento_id",
                        column: x => x.evento_id,
                        principalTable: "eventos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_categorias_financeiras_evento_id",
                table: "categorias_financeiras",
                column: "evento_id");

            migrationBuilder.CreateIndex(
                name: "IX_itens_financeiros_categoria_id",
                table: "itens_financeiros",
                column: "categoria_id");

            migrationBuilder.CreateIndex(
                name: "IX_itens_financeiros_evento_id",
                table: "itens_financeiros",
                column: "evento_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "itens_financeiros");

            migrationBuilder.DropTable(
                name: "categorias_financeiras");
        }
    }
}
