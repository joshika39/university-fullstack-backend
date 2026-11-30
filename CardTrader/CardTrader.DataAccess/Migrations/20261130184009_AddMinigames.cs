using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CardTrader.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddMinigames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Coins",
                table: "AspNetUsers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Minigames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RedeemKey = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Reward = table.Column<int>(type: "integer", nullable: false),
                    Cooldown = table.Column<TimeSpan>(type: "interval", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Minigames", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MinigameUsers",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    MinigameId = table.Column<int>(type: "integer", nullable: false),
                    LastRedeemAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MinigameUsers", x => new { x.UserId, x.MinigameId });
                    table.ForeignKey(
                        name: "FK_MinigameUsers_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MinigameUsers_Minigames_MinigameId",
                        column: x => x.MinigameId,
                        principalTable: "Minigames",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Minigames_RedeemKey",
                table: "Minigames",
                column: "RedeemKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MinigameUsers_MinigameId",
                table: "MinigameUsers",
                column: "MinigameId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MinigameUsers");

            migrationBuilder.DropTable(
                name: "Minigames");

            migrationBuilder.DropColumn(
                name: "Coins",
                table: "AspNetUsers");
        }
    }
}
