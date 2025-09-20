using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class DeploymentLinks
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("single_url")]
    public string SingleUrl { get; set; } = string.Empty;

    [JsonPropertyName("single_once_url")]
    public string SingleOnceUrl { get; set; } = string.Empty;

    [JsonPropertyName("offline_url")]
    public string OfflineUrl { get; set; } = string.Empty;

    [JsonPropertyName("preview_url")]
    public string PreviewUrl { get; set; } = string.Empty;

    [JsonPropertyName("iframe_url")]
    public string IframeUrl { get; set; } = string.Empty;

    [JsonPropertyName("single_iframe_url")]
    public string SingleIframeUrl { get; set; } = string.Empty;

    [JsonPropertyName("single_once_iframe_url")]
    public string SingleOnceIframeUrl { get; set; } = string.Empty;
}