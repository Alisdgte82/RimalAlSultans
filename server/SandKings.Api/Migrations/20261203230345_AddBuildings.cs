using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SandKings.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddBuildings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "building_definitions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    SchemaVersion = table.Column<int>(type: "integer", nullable: false),
                    MaxLevel = table.Column<int>(type: "integer", nullable: false),
                    BaseGoldCost = table.Column<long>(type: "bigint", nullable: false),
                    BaseFoodCost = table.Column<long>(type: "bigint", nullable: false),
                    BaseStoneCost = table.Column<long>(type: "bigint", nullable: false),
                    BaseWoodCost = table.Column<long>(type: "bigint", nullable: false),
                    BaseBuildSeconds = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_building_definitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "player_buildings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PlayerId = table.Column<Guid>(type: "uuid", nullable: false),
                    BuildingDefinitionId = table.Column<string>(type: "text", nullable: false),
                    Level = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CompletesAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    OperationId = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_player_buildings", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_player_buildings_PlayerId_BuildingDefinitionId",
                table: "player_buildings",
                columns: new[] { "PlayerId", "BuildingDefinitionId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "building_definitions");

            migrationBuilder.DropTable(
                name: "player_buildings");
        }
    }
}
