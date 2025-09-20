using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class ExportJobData
{
    [JsonPropertyName("fields_from_all_versions")]
    public bool FieldsFromAllVersions { get; set; }

    [JsonPropertyName("group_sep")]
    public string GroupSep { get; set; } = string.Empty;

    [JsonPropertyName("hierarchy_in_labels")]
    public bool HierarchyInLabels { get; set; }

    [JsonPropertyName("lang")]
    public string Lang { get; set; } = string.Empty;

    [JsonPropertyName("multiple_select")]
    public string MultipleSelect { get; set; } = string.Empty;

    [JsonPropertyName("source")]
    public string Source { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("fields")]
    public List<string> Fields { get; set; } = [];

    [JsonPropertyName("include_media_url")]
    public bool IncludeMediaUrl { get; set; }

    [JsonPropertyName("processing_time_seconds")]
    public double? ProcessingTimeSeconds { get; set; }
}