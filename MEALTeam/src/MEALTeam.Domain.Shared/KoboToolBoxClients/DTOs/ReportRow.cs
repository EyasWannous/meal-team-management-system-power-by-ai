using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class ReportRow
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
}
