using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dirija.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InstrutorCpf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "BirthDate",
                table: "instructors",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Cpf",
                table: "instructors",
                type: "TEXT",
                maxLength: 11,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_instructors_Cpf",
                table: "instructors",
                column: "Cpf",
                unique: true);

            // Credentials are now digits only: the demo seed used "SP-482137".
            migrationBuilder.Sql("UPDATE instructors SET DetranCredential = REPLACE(DetranCredential, 'SP-', '') WHERE DetranCredential LIKE 'SP-%';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_instructors_Cpf",
                table: "instructors");

            migrationBuilder.DropColumn(
                name: "BirthDate",
                table: "instructors");

            migrationBuilder.DropColumn(
                name: "Cpf",
                table: "instructors");
        }
    }
}
