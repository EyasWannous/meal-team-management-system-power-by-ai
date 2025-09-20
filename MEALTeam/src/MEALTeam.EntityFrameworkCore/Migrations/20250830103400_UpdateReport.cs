using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MEALTeam.Migrations
{
    /// <inheritdoc />
    public partial class UpdateReport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "MEALTeamReports");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "MEALTeamReports");

            migrationBuilder.DropColumn(
                name: "LogicalFrameworkId",
                table: "MEALTeamProjects");

            migrationBuilder.RenameColumn(
                name: "SubmissionDate",
                table: "MEALTeamReports",
                newName: "GenerationDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GenerationDate",
                table: "MEALTeamReports",
                newName: "SubmissionDate");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "MEALTeamReports",
                type: "integer",
                maxLength: 64,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "MEALTeamReports",
                type: "integer",
                maxLength: 128,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "LogicalFrameworkId",
                table: "MEALTeamProjects",
                type: "uuid",
                nullable: true);
        }
    }
}
