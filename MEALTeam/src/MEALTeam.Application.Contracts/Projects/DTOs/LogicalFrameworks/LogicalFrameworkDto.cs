using MEALTeam.Projects.LogicalFrameworks;
using System;
using Volo.Abp.Application.Dtos;

namespace MEALTeam.Projects.DTOs.LogicalFrameworks;

public class LogicalFrameworkDto : AuditedEntityDto<Guid>
{
    public Guid ProjectId { get; set; }
    public LogicalFrameworkStatus Status { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
}
