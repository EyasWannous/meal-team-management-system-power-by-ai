using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class FormChildren
{
    [JsonPropertyName("count")]
    public int Count { get; set; }
}
