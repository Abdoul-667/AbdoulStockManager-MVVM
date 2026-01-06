using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Abdoul_Ibrahima_Josue_UA2.Migrations
{
    /// <inheritdoc />
    public partial class AjoutMail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Role",
                table: "Utilisateur",
                newName: "NomComplet");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Utilisateur",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "Utilisateur");

            migrationBuilder.RenameColumn(
                name: "NomComplet",
                table: "Utilisateur",
                newName: "Role");
        }
    }
}
