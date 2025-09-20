using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class FormDataTable
{
    [JsonPropertyName("show-hxl-tags")]
    public bool ShowHxlTags { get; set; }

    [JsonPropertyName("show-group-name")]
    public bool ShowGroupName { get; set; }

    [JsonPropertyName("translation-index")]
    public int TranslationIndex { get; set; }
}
