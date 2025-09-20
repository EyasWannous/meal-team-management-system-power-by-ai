using MEALTeam.Projects.LogicalFrameworks.Activities;
using MEALTeam.Projects.LogicalFrameworks.Indicators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace MEALTeam.Projects.LogicalFrameworks;
public class LogicalFrameworkItem : FullAuditedEntity<Guid>
{
    public Guid ProjectId { get; private set; }
    public Guid? ParentId { get; private set; }
    public LogicalFrameworkItemType Type { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; } // Renamed from Description
    public DateTime? StartDate { get; set; } = null;
    public DateTime? EndDate { get; set; } = null;
    public ActivityStatus Status { get; set; }

    public IReadOnlyList<LogicalFrameworkItem> Children => _children.AsReadOnly();

    private readonly List<LogicalFrameworkItem> _children = new();

    private LogicalFrameworkItem() { }

    public LogicalFrameworkItem(
        Guid id,
        Guid projectId,
        LogicalFrameworkItemType type,
        string name,
        ActivityStatus status,
        string? description,
        DateTime? startDate,
        DateTime? endDate,
        Guid? parentId
        )
        : base(id)
    {
        ProjectId = Check.NotNull(projectId, nameof(projectId));
        ParentId = parentId;
        Type = type;
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), LogicalFrameworkConsts.MaxNameLength);
        Description = description;
        Status = status;
        StartDate = startDate;
        EndDate = endDate;
    }

    // Factory method for creating items (allows parentId to be null for Goals)
    public static LogicalFrameworkItem Create(
        Guid projectId,
        LogicalFrameworkItemType type,
        string name,
        ActivityStatus status,
        string? description,
        DateTime? startDate,
        DateTime? endDate,
        Guid? parentId = null)
    {
        if (type == LogicalFrameworkItemType.Goal && parentId != null)
            throw new BusinessException("MEALTeam:GoalCannotHaveParent");

        return new LogicalFrameworkItem(
            Guid.NewGuid(),
            projectId,
            type,
            name,
            status,
            description,
            startDate, 
            endDate,
            parentId);
    }

    // Update methods
    public void UpdateName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), LogicalFrameworkConsts.MaxNameLength);
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
    }

    public void UpdateStatus(ActivityStatus status)
    {
        Status = status;
    }
}