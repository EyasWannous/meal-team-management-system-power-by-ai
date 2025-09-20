using MEALTeam.Projects.LogicalFrameworks.Activities;
using System;

namespace MEALTeam.Projects.DTOs.LogicalFrameworks;

public class UpdateLogicalFrameworkItemDto
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public ActivityStatus Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
