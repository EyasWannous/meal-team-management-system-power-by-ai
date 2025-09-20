using System;

namespace MEALTeam.Projects.DTOs.Projects;

public class AddProjectUserDto
{
    public Guid UserId { get; set; }
    public DateTime? AssignedDate { get; set; }
}