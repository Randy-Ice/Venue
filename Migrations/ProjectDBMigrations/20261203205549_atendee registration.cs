using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Venue.Migrations.ProjectDBMigrations
{
    /// <inheritdoc />
    public partial class atendeeregistration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AttendeeRegistrations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AtendeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendeeRegistrations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttendeeRegistrations_Atendees_AtendeeId",
                        column: x => x.AtendeeId,
                        principalTable: "Atendees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AttendeeRegistrations_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AttendeeRegistrations_AtendeeId",
                table: "AttendeeRegistrations",
                column: "AtendeeId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendeeRegistrations_EventId",
                table: "AttendeeRegistrations",
                column: "EventId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AttendeeRegistrations");
        }
    }
}
