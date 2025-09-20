using MEALTeam.Projects.LogicalFrameworks;
using MEALTeam.Projects.LogicalFrameworks.Activities;
using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace MEALTeam.Projects.DTOs.LogicalFrameworks;

public class LogicalFrameworkItemDto : AuditedEntityDto<Guid>
{
    public Guid ProjectId { get; set; }
    public Guid? ParentId { get; set; }
    public LogicalFrameworkItemType Type { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public ActivityStatus Status { get; set; }
    public List<LogicalFrameworkItemDto> Children { get; set; } = new List<LogicalFrameworkItemDto>();
}
