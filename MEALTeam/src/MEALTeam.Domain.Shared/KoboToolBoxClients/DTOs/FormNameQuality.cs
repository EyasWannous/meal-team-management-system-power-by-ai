using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class FormNameQuality
{
    [JsonPropertyName("ok")]
    public int Ok { get; set; }

    [JsonPropertyName("bad")]
    public int Bad { get; set; }

    [JsonPropertyName("good")]
    public int Good { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }

    [JsonPropertyName("firsts")]
    public Dictionary<string, FormNameQualityFirst> Firsts { get; set; } = [];
}
