using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class GetSubmissionsRequest
{
    [JsonPropertyName("form_uid")]
    public string FormUid { get; set; } = string.Empty;

    [JsonPropertyName("use_labels")]
    public bool UseLabels { get; set; } = true;
}
