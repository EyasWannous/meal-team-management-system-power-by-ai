using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MEALTeam.Migrations
{
    /// <inheritdoc />
    public partial class updatedatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MEALTeamTeamMembers");

            migrationBuilder.DropTable(
                name: "MEALTeamTeams");

            migrationBuilder.DropColumn(
                name: "Responsibilities",
                table: "MEALTeamProjectUsers");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "MEALTeamProjectUsers");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "MEALTeamProjectUsers");

            migrationBuilder.DropColumn(
                name: "TimeAllocation",
                table: "MEALTeamProjectUsers");

            migrationBuilder.DropColumn(
                name: "MealOfficerId",
                table: "MEALTeamProjects");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "MEALTeamProjects");

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "AbpUsers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "AbpUsers",
                type: "character varying(13)",
                maxLength: 13,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ExpertiseAreas",
                table: "AbpUsers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                table: "AbpUsers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastLogin",
                table: "AbpUsers",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfilePicturePath",
                table: "AbpUsers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "AbpUsers",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamProjects_ProjectManagerId",
                table: "MEALTeamProjects",
                column: "ProjectManagerId");

            migrationBuilder.AddForeignKey(
                name: "FK_MEALTeamProjects_AbpUsers_ProjectManagerId",
                table: "MEALTeamProjects",
                column: "ProjectManagerId",
                principalTable: "AbpUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MEALTeamProjectUsers_AbpUsers_UserId",
                table: "MEALTeamProjectUsers",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MEALTeamProjects_AbpUsers_ProjectManagerId",
                table: "MEALTeamProjects");

            migrationBuilder.DropForeignKey(
                name: "FK_MEALTeamProjectUsers_AbpUsers_UserId",
                table: "MEALTeamProjectUsers");

            migrationBuilder.DropIndex(
                name: "IX_MEALTeamProjects_ProjectManagerId",
                table: "MEALTeamProjects");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "AbpUsers");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "AbpUsers");

            migrationBuilder.DropColumn(
                name: "ExpertiseAreas",
                table: "AbpUsers");

            migrationBuilder.DropColumn(
                name: "JobTitle",
                table: "AbpUsers");

            migrationBuilder.DropColumn(
                name: "LastLogin",
                table: "AbpUsers");

            migrationBuilder.DropColumn(
                name: "ProfilePicturePath",
                table: "AbpUsers");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "AbpUsers");

            migrationBuilder.AddColumn<string>(
                name: "Responsibilities",
                table: "MEALTeamProjectUsers",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Role",
                table: "MEALTeamProjectUsers",
                type: "integer",
                maxLength: 64,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "MEALTeamProjectUsers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "TimeAllocation",
                table: "MEALTeamProjectUsers",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MealOfficerId",
                table: "MEALTeamProjects",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TeamId",
                table: "MEALTeamProjects",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MEALTeamTeams",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ExtraProperties = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    LeadUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    MaxMembers = table.Column<int>(type: "integer", nullable: true),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamTeams", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamTeamMembers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Permissions = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Role = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamTeamMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MEALTeamTeamMembers_MEALTeamTeams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "MEALTeamTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamTeamMembers_TeamId",
                table: "MEALTeamTeamMembers",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamTeamMembers_UserId",
                table: "MEALTeamTeamMembers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamTeams_Name",
                table: "MEALTeamTeams",
                column: "Name");
        }
    }
}
