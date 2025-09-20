using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MEALTeam.Migrations
{
    /// <inheritdoc />
    public partial class logicalframeworkprojectId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LogicalFrameworkId",
                table: "LogicalFrameworkItems",
                newName: "ProjectId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProjectId",
                table: "LogicalFrameworkItems",
                newName: "LogicalFrameworkId");
        }
    }
}
