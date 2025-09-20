using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class FormExportSettingsDetails
{
    [JsonPropertyName("lang")]
    public string Lang { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("fields")]
    public List<string> Fields { get; set; } = [];

    [JsonPropertyName("group_sep")]
    public string GroupSep { get; set; } = string.Empty;

    [JsonPropertyName("multiple_select")]
    public string MultipleSelect { get; set; } = string.Empty;

    [JsonPropertyName("include_media_url")]
    public bool IncludeMediaUrl { get; set; }

    [JsonPropertyName("hierarchy_in_labels")]
    public bool HierarchyInLabels { get; set; }

    [JsonPropertyName("fields_from_all_versions")]
    public bool FieldsFromAllVersions { get; set; }
}
