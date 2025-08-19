using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Beam.Data.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class AddSymptomsHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SymptomPredictions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PatientId = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ModelResult = table.Column<string>(type: "jsonb", nullable: false),
                    UserRequest = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SymptomPredictions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SymptomPredictions_Users_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MRIScans_PatientId",
                table: "MRIScans",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_SymptomPredictions_PatientId",
                table: "SymptomPredictions",
                column: "PatientId");

            migrationBuilder.AddForeignKey(
                name: "FK_MRIScans_Users_PatientId",
                table: "MRIScans",
                column: "PatientId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MRIScans_Users_PatientId",
                table: "MRIScans");

            migrationBuilder.DropTable(
                name: "SymptomPredictions");

            migrationBuilder.DropIndex(
                name: "IX_MRIScans_PatientId",
                table: "MRIScans");
        }
    }
}
