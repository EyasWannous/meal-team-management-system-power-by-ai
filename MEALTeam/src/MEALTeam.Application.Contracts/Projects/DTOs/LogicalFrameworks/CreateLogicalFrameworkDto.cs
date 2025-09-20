using MEALTeam.Projects.LogicalFrameworks;
using System;

namespace MEALTeam.Projects.DTOs.LogicalFrameworks;

public class CreateLogicalFrameworkDto
{
    public Guid ProjectId { get; set; }
    public LogicalFrameworkStatus Status { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
}
