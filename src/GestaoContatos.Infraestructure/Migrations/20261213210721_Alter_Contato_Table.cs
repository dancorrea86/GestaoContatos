using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoContatos.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class Alter_Contato_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Descricao",
                table: "Contatos",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FotoUrl",
                table: "Contatos",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Descricao",
                table: "Contatos");

            migrationBuilder.DropColumn(
                name: "FotoUrl",
                table: "Contatos");
        }
    }
}
