namespace MEALTeam.KoboToolBoxServices.DTOs;

public class FormSubmissionUrlDto
{
    public string Uid { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool DeploymentActive { get; set; }
    public SubmissionLinks Links { get; set; } = new SubmissionLinks();
}
