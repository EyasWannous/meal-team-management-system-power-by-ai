using MEALTeam.Projects.LogicalFrameworks;
using MEALTeam.Projects.LogicalFrameworks.Activities;
using System;
using System.Diagnostics;

namespace MEALTeam.Projects.DTOs.LogicalFrameworks;

public class CreateLogicalFrameworkItemDto
{
    public Guid ProjectId { get; set; }
    public Guid? ParentId { get; set; }
    public LogicalFrameworkItemType Type { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public ActivityStatus Status { get; set; }
}
