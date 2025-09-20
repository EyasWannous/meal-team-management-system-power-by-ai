using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class ExportRequest
{
    [JsonPropertyName("form_uid")]
    public string FormUid { get; set; } = string.Empty;
    
    [JsonPropertyName("use_labels")]
    public bool UseLabels { get; set; } = true;
    
    [JsonPropertyName("format")]
    public string Format { get; set; } = "csv";
}
