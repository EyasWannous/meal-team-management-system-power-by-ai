using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class ExportXMLRequest
{
    [JsonPropertyName("fields_from_all_versions")]
    public bool FieldsFromAllVersions { get; set; } = true;

    [JsonPropertyName("fields")]
    public List<string> Fields { get; set; } = [];

    [JsonPropertyName("group_sep")]
    public string GroupSep { get; set; } = "/";

    [JsonPropertyName("hierarchy_in_labels")]
    public bool HierarchyInLabels { get; set; } = true;

    [JsonPropertyName("lang")]
    public string Lang { get; set; } = "_xml";

    [JsonPropertyName("multiple_select")]
    public string MultipleSelect { get; set; } = "both";

    [JsonPropertyName("type")]
    public string Type { get; set; } = "csv";

    [JsonPropertyName("include_media_url")]
    public bool IncludeMediaUrl { get; set; } = true;

    // Optional advanced parameters
    [JsonPropertyName("query")]
    public Dictionary<string, object>? Query { get; set; }

    [JsonPropertyName("submission_ids")]
    public List<int>? SubmissionIds { get; set; }

    [JsonPropertyName("flatten")]
    public bool? Flatten { get; set; }
}
