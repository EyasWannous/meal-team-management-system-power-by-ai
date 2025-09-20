using System;
using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class FormExportSetting
{
    [JsonPropertyName("uid")]
    public string Uid { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("data_url_csv")]
    public string DataUrlCsv { get; set; } = string.Empty;

    [JsonPropertyName("data_url_xlsx")]
    public string DataUrlXlsx { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("date_modified")]
    public DateTime? DateModified { get; set; }

    [JsonPropertyName("export_settings")]
    public FormExportSettingsDetails ExportSettingsDetails { get; set; } = new FormExportSettingsDetails();
}
