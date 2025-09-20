using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class ReportData
{
    [JsonPropertyName("total_count")]
    public int TotalCount { get; set; }

    [JsonPropertyName("not_provided")]
    public int NotProvided { get; set; }

    [JsonPropertyName("provided")]
    public int Provided { get; set; }

    [JsonPropertyName("show_graph")]
    public bool ShowGraph { get; set; }

    [JsonPropertyName("responses")]
    public List<string> Responses { get; set; } = new List<string>();

    [JsonPropertyName("frequencies")]
    public List<int> Frequencies { get; set; } = new List<int>();

    [JsonPropertyName("percentages")]
    public List<double> Percentages { get; set; } = new List<double>();
}