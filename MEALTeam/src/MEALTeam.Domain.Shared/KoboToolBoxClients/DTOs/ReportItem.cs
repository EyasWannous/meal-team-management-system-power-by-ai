using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class ReportItem
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("row")]
    public ReportRow Row { get; set; } = new ReportRow();

    [JsonPropertyName("data")]
    public ReportData Data { get; set; } = new ReportData();

    [JsonPropertyName("kuid")]
    public string Kuid { get; set; } = string.Empty;

    [JsonPropertyName("style")]
    public Dictionary<string, object> Style { get; set; } = new Dictionary<string, object>();
}
