using System;

namespace MEALTeam.Projects.DTOs.Projects;

public class UpdateProjectDto
{
    public string Name { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ProjectPriority Priority { get; set; }
    public string? Description { get; set; }
    public string? Location { get; set; }
    public Guid? ProjectManagerId { get; set; }
    public string? FormId { get; set; }
}
