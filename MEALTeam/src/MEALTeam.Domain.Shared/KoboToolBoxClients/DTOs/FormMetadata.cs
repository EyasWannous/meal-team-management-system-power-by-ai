using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class FormMetadata
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("date_created")]
    public DateTime? DateCreated { get; set; }

    [JsonPropertyName("date_modified")]
    public DateTime? DateModified { get; set; }

    [JsonPropertyName("date_deployed")]
    public DateTime? DateDeployed { get; set; }

    [JsonPropertyName("owner")]
    public string Owner { get; set; } = string.Empty;

    [JsonPropertyName("summary")]
    public FormSummary Summary { get; set; } = new FormSummary();

    [JsonPropertyName("owner__username")]
    public string OwnerUsername { get; set; } = string.Empty;

    [JsonPropertyName("parent")]
    public string? Parent { get; set; }

    [JsonPropertyName("uid")]
    public string Uid { get; set; } = string.Empty;

    [JsonPropertyName("tag_string")]
    public string TagString { get; set; } = string.Empty;

    [JsonPropertyName("settings")]
    public FormSettings Settings { get; set; } = new FormSettings();

    [JsonPropertyName("kind")]
    public string Kind { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("asset_type")]
    public string AssetType { get; set; } = string.Empty;

    [JsonPropertyName("version_id")]
    public string VersionId { get; set; } = string.Empty;

    [JsonPropertyName("has_deployment")]
    public bool HasDeployment { get; set; }

    [JsonPropertyName("deployed_version_id")]
    public string? DeployedVersionId { get; set; }

    [JsonPropertyName("deployment__active")]
    public bool DeploymentActive { get; set; }

    [JsonPropertyName("deployment__submission_count")]
    public int DeploymentSubmissionCount { get; set; }

    [JsonPropertyName("deployment__last_submission_time")]
    public DateTime? DeploymentLastSubmissionTime { get; set; }

    [JsonPropertyName("deployment__encrypted")]
    public bool DeploymentEncrypted { get; set; }

    [JsonPropertyName("deployment__uuid")]
    public string? DeploymentUuid { get; set; }

    [JsonPropertyName("deployment_status")]
    public string DeploymentStatus { get; set; } = string.Empty;

    [JsonPropertyName("permissions")]
    public List<FormPermission> Permissions { get; set; } = [];

    [JsonPropertyName("export_settings")]
    public List<FormExportSetting> ExportSettings { get; set; } = [];

    [JsonPropertyName("downloads")]
    public List<FormDownload> Downloads { get; set; } = [];

    [JsonPropertyName("data")]
    public string Data { get; set; } = string.Empty;

    [JsonPropertyName("subscribers_count")]
    public int SubscribersCount { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("access_types")]
    public string? AccessTypes { get; set; }

    [JsonPropertyName("children")]
    public FormChildren Children { get; set; } = new FormChildren();

    [JsonPropertyName("data_sharing")]
    public Dictionary<string, object> DataSharing { get; set; } = []; // Empty in samples, but kept as dict for flexibility

    [JsonPropertyName("owner_label")]
    public string OwnerLabel { get; set; } = string.Empty;
}
