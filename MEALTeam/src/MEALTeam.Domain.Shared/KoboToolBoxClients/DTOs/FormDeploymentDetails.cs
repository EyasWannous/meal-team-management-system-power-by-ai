using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class FormDeploymentDetails
{
    [JsonPropertyName("uid")]
    public string Uid { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("deployment__active")]
    public bool DeploymentActive { get; set; }

    [JsonPropertyName("deployment__links")]
    public DeploymentLinks Links { get; set; } = new DeploymentLinks();
}
