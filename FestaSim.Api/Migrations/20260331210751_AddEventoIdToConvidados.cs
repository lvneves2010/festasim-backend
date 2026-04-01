using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FestaSim.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddEventoIdToConvidados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "evento_id",
                table: "convidados",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_convidados_evento_id",
                table: "convidados",
                column: "evento_id");

            migrationBuilder.AddForeignKey(
                name: "FK_convidados_eventos_evento_id",
                table: "convidados",
                column: "evento_id",
                principalTable: "eventos",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_convidados_eventos_evento_id",
                table: "convidados");

            migrationBuilder.DropIndex(
                name: "IX_convidados_evento_id",
                table: "convidados");

            migrationBuilder.DropColumn(
                name: "evento_id",
                table: "convidados");
        }
    }
}
