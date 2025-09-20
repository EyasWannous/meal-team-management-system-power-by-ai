using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class FormSettings
{
    [JsonPropertyName("sector")]
    public FormSector Sector { get; set; } = new FormSector();

    [JsonPropertyName("country")]
    public List<FormCountry> Country { get; set; } = [];

    [JsonPropertyName("data-table")]
    public FormDataTable? DataTable { get; set; } // Optional, seen in some samples

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("organization")]
    public string Organization { get; set; } = string.Empty;

    [JsonPropertyName("country_codes")]
    public List<string> CountryCodes { get; set; } = [];

    [JsonPropertyName("collects_pii")]
    public string? CollectsPii { get; set; } // Optional, null in samples

    [JsonPropertyName("operational_purpose")]
    public string? OperationalPurpose { get; set; } // Optional, null in samples
}
