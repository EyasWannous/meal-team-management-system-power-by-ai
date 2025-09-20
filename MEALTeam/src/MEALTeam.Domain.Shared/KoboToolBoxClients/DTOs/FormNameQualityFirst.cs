using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class FormNameQualityFirst
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("index")]
    public int Index { get; set; }

    [JsonPropertyName("label")]
    public List<string?> Labels { get; set; } = [];
}
