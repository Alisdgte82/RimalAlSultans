using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SandKings.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddArmy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "army_training_queue",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OperationId = table.Column<Guid>(type: "uuid", nullable: false),
                    PlayerId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitDefinitionId = table.Column<string>(type: "text", nullable: false),
                    Count = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    CompletesAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_army_training_queue", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "player_armies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PlayerId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitDefinitionId = table.Column<string>(type: "text", nullable: false),
                    Count = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_player_armies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "unit_definitions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    SchemaVersion = table.Column<int>(type: "integer", nullable: false),
                    GoldCost = table.Column<long>(type: "bigint", nullable: false),
                    FoodCost = table.Column<long>(type: "bigint", nullable: false),
                    WoodCost = table.Column<long>(type: "bigint", nullable: false),
                    StoneCost = table.Column<long>(type: "bigint", nullable: false),
                    TrainingSecondsPerUnit = table.Column<int>(type: "integer", nullable: false),
                    Attack = table.Column<long>(type: "bigint", nullable: false),
                    Defense = table.Column<long>(type: "bigint", nullable: false),
                    Health = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unit_definitions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_army_training_queue_OperationId",
                table: "army_training_queue",
                column: "OperationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_army_training_queue_PlayerId_CompletesAtUtc_Status",
                table: "army_training_queue",
                columns: new[] { "PlayerId", "CompletesAtUtc", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_player_armies_PlayerId_UnitDefinitionId",
                table: "player_armies",
                columns: new[] { "PlayerId", "UnitDefinitionId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "army_training_queue");

            migrationBuilder.DropTable(
                name: "player_armies");

            migrationBuilder.DropTable(
                name: "unit_definitions");
        }
    }
}
