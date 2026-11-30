using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NZWalks.Api.Migrations
{
    /// <inheritdoc />
    public partial class RenameWalkDifficultyTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Walks_WaikDifficulty_WaikDifficultyId",
                table: "Walks");

            migrationBuilder.DropTable(
                name: "WaikDifficulty");

            migrationBuilder.CreateTable(
                name: "WalkDifficulty",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WalkDifficulty", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Walks_WalkDifficulty_WaikDifficultyId",
                table: "Walks",
                column: "WaikDifficultyId",
                principalTable: "WalkDifficulty",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Walks_WalkDifficulty_WaikDifficultyId",
                table: "Walks");

            migrationBuilder.DropTable(
                name: "WalkDifficulty");

            migrationBuilder.CreateTable(
                name: "WaikDifficulty",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WaikDifficulty", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Walks_WaikDifficulty_WaikDifficultyId",
                table: "Walks",
                column: "WaikDifficultyId",
                principalTable: "WaikDifficulty",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
