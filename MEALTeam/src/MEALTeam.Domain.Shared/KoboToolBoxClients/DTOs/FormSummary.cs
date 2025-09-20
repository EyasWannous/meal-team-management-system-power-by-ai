using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class FormSummary
{
    [JsonPropertyName("geo")]
    public bool Geo { get; set; }

    [JsonPropertyName("labels")]
    public List<string> Labels { get; set; } = [];

    [JsonPropertyName("columns")]
    public List<string> Columns { get; set; } = [];

    [JsonPropertyName("lock_all")]
    public bool LockAll { get; set; }

    [JsonPropertyName("lock_any")]
    public bool LockAny { get; set; }

    [JsonPropertyName("languages")]
    public List<string> Languages { get; set; } = [];

    [JsonPropertyName("row_count")]
    public int RowCount { get; set; }

    [JsonPropertyName("name_quality")]
    public FormNameQuality NameQuality { get; set; } = new FormNameQuality();

    [JsonPropertyName("default_translation")]
    public string? DefaultTranslation { get; set; }
}
