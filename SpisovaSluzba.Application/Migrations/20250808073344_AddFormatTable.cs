using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpisovaSluzba.Application.Migrations
{
    /// <inheritdoc />
    public partial class AddFormatTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "FormatId",
                table: "documents",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "formats",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_formats", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_documents_FormatId",
                table: "documents",
                column: "FormatId");

            migrationBuilder.AddForeignKey(
                name: "FK_documents_formats_FormatId",
                table: "documents",
                column: "FormatId",
                principalTable: "formats",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_documents_formats_FormatId",
                table: "documents");

            migrationBuilder.DropTable(
                name: "formats");

            migrationBuilder.DropIndex(
                name: "IX_documents_FormatId",
                table: "documents");

            migrationBuilder.DropColumn(
                name: "FormatId",
                table: "documents");
        }
    }
}
