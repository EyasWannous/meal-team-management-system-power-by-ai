using MEALTeam.Projects.LogicalFrameworks;
using System;

namespace MEALTeam.Projects.DTOs.LogicalFrameworks;

public class UpdateLogicalFrameworkDto
{
    public Guid ProjectId { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public LogicalFrameworkStatus Status { get; set; }
}
