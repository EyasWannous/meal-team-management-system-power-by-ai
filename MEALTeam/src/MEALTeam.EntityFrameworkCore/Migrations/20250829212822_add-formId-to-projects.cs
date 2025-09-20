using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MEALTeam.Migrations
{
    /// <inheritdoc />
    public partial class addformIdtoprojects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "MEALTeamReports");

            migrationBuilder.AddColumn<string>(
                name: "FormId",
                table: "MEALTeamProjects",
                type: "text",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MEALTeamReports_MEALTeamProjects_ProjectId",
                table: "MEALTeamReports",
                column: "ProjectId",
                principalTable: "MEALTeamProjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MEALTeamReports_MEALTeamProjects_ProjectId",
                table: "MEALTeamReports");

            migrationBuilder.DropColumn(
                name: "FormId",
                table: "MEALTeamProjects");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "MEALTeamReports",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);
        }
    }
}
