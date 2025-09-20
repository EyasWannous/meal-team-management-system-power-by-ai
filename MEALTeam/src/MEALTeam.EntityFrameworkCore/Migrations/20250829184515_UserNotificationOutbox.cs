using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MEALTeam.Migrations
{
    /// <inheritdoc />
    public partial class UserNotificationOutbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.RenameColumn(
                name: "NotificationId",
                table: "MEALTeamUserNotifications",
                newName: "NotificationOutboxId");

            migrationBuilder.AddColumn<string>(
                name: "Classification",
                table: "MEALTeamFeedbacks",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamUserNotifications_NotificationOutboxId",
                table: "MEALTeamUserNotifications",
                column: "NotificationOutboxId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamUserNotifications_UserId",
                table: "MEALTeamUserNotifications",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_MEALTeamUserNotifications_AbpUsers_UserId",
                table: "MEALTeamUserNotifications",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MEALTeamUserNotifications_MEALTeamNotificationOutboxs_Notif~",
                table: "MEALTeamUserNotifications",
                column: "NotificationOutboxId",
                principalTable: "MEALTeamNotificationOutboxs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MEALTeamUserNotifications_AbpUsers_UserId",
                table: "MEALTeamUserNotifications");

            migrationBuilder.DropForeignKey(
                name: "FK_MEALTeamUserNotifications_MEALTeamNotificationOutboxs_Notif~",
                table: "MEALTeamUserNotifications");

            migrationBuilder.DropIndex(
                name: "IX_MEALTeamUserNotifications_NotificationOutboxId",
                table: "MEALTeamUserNotifications");

            migrationBuilder.DropIndex(
                name: "IX_MEALTeamUserNotifications_UserId",
                table: "MEALTeamUserNotifications");

            migrationBuilder.DropColumn(
                name: "Classification",
                table: "MEALTeamFeedbacks");

            migrationBuilder.RenameColumn(
                name: "NotificationOutboxId",
                table: "MEALTeamUserNotifications",
                newName: "NotificationId");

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
        }
    }
}
