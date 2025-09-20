using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MEALTeam.Migrations
{
    /// <inheritdoc />
    public partial class updateindicators : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:hstore", ",,");

            migrationBuilder.CreateTable(
                name: "LogicalFrameworkItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LogicalFrameworkId = table.Column<Guid>(type: "uuid", nullable: false),
                    ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    LogicalFrameworkItemId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogicalFrameworkItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LogicalFrameworkItems_LogicalFrameworkItems_LogicalFramewor~",
                        column: x => x.LogicalFrameworkItemId,
                        principalTable: "LogicalFrameworkItems",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamAIAnalyses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<int>(type: "integer", maxLength: 128, nullable: false),
                    AnalysisDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Results = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    Recommendations = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    DataSource = table.Column<int>(type: "integer", maxLength: 512, nullable: true),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExtraProperties = table.Column<string>(type: "text", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamAIAnalyses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamDataCollectionForms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FormName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    FormType = table.Column<int>(type: "integer", maxLength: 128, nullable: false),
                    Status = table.Column<int>(type: "integer", maxLength: 64, nullable: false),
                    ExternalFormId = table.Column<string>(type: "text", nullable: true),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExtraProperties = table.Column<string>(type: "text", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamDataCollectionForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamEvaluations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<int>(type: "integer", maxLength: 128, nullable: false),
                    StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", maxLength: 64, nullable: false),
                    Methodology = table.Column<int>(type: "integer", maxLength: 2000, nullable: true),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    ResponsibleUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExtraProperties = table.Column<string>(type: "text", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamEvaluations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamIndicators",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Type = table.Column<int>(type: "integer", maxLength: 64, nullable: false),
                    Unit = table.Column<int>(type: "integer", maxLength: 64, nullable: false),
                    Baseline = table.Column<int>(type: "integer", nullable: true),
                    Target = table.Column<int>(type: "integer", nullable: true),
                    FrequencyOfMeasurement = table.Column<int>(type: "integer", maxLength: 64, nullable: false),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamIndicators", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamKnowledgeResources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Type = table.Column<int>(type: "integer", maxLength: 64, nullable: true),
                    FilePath = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    Tags = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    ExtraProperties = table.Column<string>(type: "text", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamKnowledgeResources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamLogicalFrameworks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", maxLength: 64, nullable: false),
                    ApprovedBy = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamLogicalFrameworks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamNotificationOutboxs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Body = table.Column<string>(type: "text", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: true),
                    Icon = table.Column<string>(type: "text", nullable: true),
                    ClickAction = table.Column<string>(type: "text", nullable: true),
                    TargetType = table.Column<string>(type: "text", nullable: true),
                    TargetToken = table.Column<string>(type: "text", nullable: true),
                    TargetTopic = table.Column<string>(type: "text", nullable: true),
                    TargetCondition = table.Column<string>(type: "text", nullable: true),
                    TargetTokens = table.Column<List<string>>(type: "text[]", nullable: false),
                    Data = table.Column<Dictionary<string, string>>(type: "hstore", nullable: false),
                    Priority = table.Column<int>(type: "integer", nullable: false),
                    TimeToLive = table.Column<TimeSpan>(type: "interval", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    RetryCount = table.Column<int>(type: "integer", nullable: false),
                    MaxRetries = table.Column<int>(type: "integer", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastRetryAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ResponseId = table.Column<string>(type: "text", nullable: true),
                    ErrorMessage = table.Column<string>(type: "text", nullable: true),
                    SuccessCount = table.Column<int>(type: "integer", nullable: true),
                    FailureCount = table.Column<int>(type: "integer", nullable: true),
                    FailedTokens = table.Column<List<string>>(type: "text[]", nullable: false),
                    Source = table.Column<string>(type: "text", nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamNotificationOutboxs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamProjects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Location = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProjectManagerId = table.Column<Guid>(type: "uuid", nullable: true),
                    MealOfficerId = table.Column<Guid>(type: "uuid", nullable: true),
                    Priority = table.Column<int>(type: "integer", nullable: false),
                    Category = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    TargetBeneficiaries = table.Column<int>(type: "integer", nullable: true),
                    Objectives = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ExpectedOutcomes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    LogicalFrameworkId = table.Column<Guid>(type: "uuid", nullable: true),
                    ExtraProperties = table.Column<string>(type: "text", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamProjects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamReports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Type = table.Column<int>(type: "integer", maxLength: 128, nullable: false),
                    Status = table.Column<int>(type: "integer", maxLength: 64, nullable: false),
                    FilePath = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    SubmissionDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExtraProperties = table.Column<string>(type: "text", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamReports", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamTeams",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    LeadUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    MaxMembers = table.Column<int>(type: "integer", nullable: true),
                    ExtraProperties = table.Column<string>(type: "text", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamTeams", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamUserDeviceTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FCMDeviceToken = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    DeviceType = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DeviceId = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamUserDeviceTokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamUserNotifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    NotificationId = table.Column<Guid>(type: "uuid", nullable: false),
                    NotificationType = table.Column<int>(type: "integer", nullable: false),
                    Success = table.Column<bool>(type: "boolean", nullable: true),
                    CompletionDateTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    FailureReason = table.Column<string>(type: "text", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamUserNotifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamEvaluationFindings",
                columns: table => new
                {
                    EvaluationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FindingType = table.Column<int>(type: "integer", maxLength: 128, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Recommendation = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Priority = table.Column<int>(type: "integer", maxLength: 64, nullable: false),
                    ResponsiblePerson = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamEvaluationFindings", x => new { x.EvaluationId, x.Id });
                    table.ForeignKey(
                        name: "FK_MEALTeamEvaluationFindings_MEALTeamEvaluations_EvaluationId",
                        column: x => x.EvaluationId,
                        principalTable: "MEALTeamEvaluations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamIndicatorValues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MeasurementDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Value = table.Column<int>(type: "integer", nullable: false),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IndicatorId = table.Column<Guid>(type: "uuid", nullable: false),
                    CollectedByUserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamIndicatorValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MEALTeamIndicatorValues_MEALTeamIndicators_IndicatorId",
                        column: x => x.IndicatorId,
                        principalTable: "MEALTeamIndicators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamFeedbacks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Content = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Priority = table.Column<int>(type: "integer", maxLength: 64, nullable: true),
                    Category = table.Column<int>(type: "integer", maxLength: 64, nullable: true),
                    DateReceived = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsBeneficiary = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    VolunteerId = table.Column<Guid>(type: "uuid", nullable: true),
                    ExtraProperties = table.Column<string>(type: "text", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamFeedbacks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MEALTeamFeedbacks_MEALTeamProjects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "MEALTeamProjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamProjectUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Role = table.Column<int>(type: "integer", maxLength: 64, nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Responsibilities = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    TimeAllocation = table.Column<decimal>(type: "numeric", nullable: true),
                    AssignedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEALTeamProjectUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MEALTeamProjectUsers_MEALTeamProjects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "MEALTeamProjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MEALTeamTeamMembers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Role = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Permissions = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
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
                name: "IX_LogicalFrameworkItems_LogicalFrameworkItemId",
                table: "LogicalFrameworkItems",
                column: "LogicalFrameworkItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamAIAnalyses_ProjectId",
                table: "MEALTeamAIAnalyses",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamDataCollectionForms_ProjectId",
                table: "MEALTeamDataCollectionForms",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamEvaluationFindings_EvaluationId",
                table: "MEALTeamEvaluationFindings",
                column: "EvaluationId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamEvaluations_ProjectId",
                table: "MEALTeamEvaluations",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamEvaluations_ResponsibleUserId",
                table: "MEALTeamEvaluations",
                column: "ResponsibleUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamFeedbacks_ProjectId",
                table: "MEALTeamFeedbacks",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamIndicatorValues_CollectedByUserId",
                table: "MEALTeamIndicatorValues",
                column: "CollectedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamIndicatorValues_IndicatorId",
                table: "MEALTeamIndicatorValues",
                column: "IndicatorId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamKnowledgeResources_Title",
                table: "MEALTeamKnowledgeResources",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamLogicalFrameworks_ProjectId",
                table: "MEALTeamLogicalFrameworks",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamProjects_Name",
                table: "MEALTeamProjects",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamProjects_Status",
                table: "MEALTeamProjects",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamProjectUsers_ProjectId",
                table: "MEALTeamProjectUsers",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamProjectUsers_UserId",
                table: "MEALTeamProjectUsers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamReports_ProjectId",
                table: "MEALTeamReports",
                column: "ProjectId");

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

            migrationBuilder.CreateIndex(
                name: "IX_MEALTeamUserDeviceTokens_FCMDeviceToken",
                table: "MEALTeamUserDeviceTokens",
                column: "FCMDeviceToken",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LogicalFrameworkItems");

            migrationBuilder.DropTable(
                name: "MEALTeamAIAnalyses");

            migrationBuilder.DropTable(
                name: "MEALTeamDataCollectionForms");

            migrationBuilder.DropTable(
                name: "MEALTeamEvaluationFindings");

            migrationBuilder.DropTable(
                name: "MEALTeamFeedbacks");

            migrationBuilder.DropTable(
                name: "MEALTeamIndicatorValues");

            migrationBuilder.DropTable(
                name: "MEALTeamKnowledgeResources");

            migrationBuilder.DropTable(
                name: "MEALTeamLogicalFrameworks");

            migrationBuilder.DropTable(
                name: "MEALTeamNotificationOutboxs");

            migrationBuilder.DropTable(
                name: "MEALTeamProjectUsers");

            migrationBuilder.DropTable(
                name: "MEALTeamReports");

            migrationBuilder.DropTable(
                name: "MEALTeamTeamMembers");

            migrationBuilder.DropTable(
                name: "MEALTeamUserDeviceTokens");

            migrationBuilder.DropTable(
                name: "MEALTeamUserNotifications");

            migrationBuilder.DropTable(
                name: "MEALTeamEvaluations");

            migrationBuilder.DropTable(
                name: "MEALTeamIndicators");

            migrationBuilder.DropTable(
                name: "MEALTeamProjects");

            migrationBuilder.DropTable(
                name: "MEALTeamTeams");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:hstore", ",,");
        }
    }
}
