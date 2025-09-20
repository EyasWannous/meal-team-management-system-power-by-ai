using System;

namespace MEALTeam.Projects.DTOs.Projects;

public class ProjectUserDto
{
    public Guid ProjectId { get; set; }
    public Guid UserId { get; set; }
    public ProjectUserRole Role { get; set; }
    public ProjectUserStatus Status { get; set; }
    public string? Responsibilities { get; set; }
    public decimal? TimeAllocation { get; set; }
    public DateTime? AssignedDate { get; set; }
}
