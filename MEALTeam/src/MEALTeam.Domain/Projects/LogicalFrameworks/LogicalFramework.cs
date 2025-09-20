using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace MEALTeam.Projects.LogicalFrameworks;
public class LogicalFramework : FullAuditedEntity<Guid>
{
    public LogicalFrameworkStatus Status { get; private set; }
    public string? ApprovedBy { get; private set; }
    public DateTime? ApprovedDate { get; private set; }
    public Guid ProjectId { get; private set; }

    private LogicalFramework() { }

    public LogicalFramework(
        Guid id,
        Guid projectId,
        LogicalFrameworkStatus status = LogicalFrameworkStatus.Draft,
        string? approvedBy = null,
        DateTime? approvedDate = null)
        : base(id)
    {
        ProjectId = Check.NotNull(projectId, nameof(projectId));
        Status = status;
        ApprovedBy = approvedBy;
        ApprovedDate = approvedDate;
    }

    public void Approve(string approvedBy, DateTime approvedDate)
    {
        ApprovedBy = Check.NotNullOrWhiteSpace(approvedBy, nameof(approvedBy), LogicalFrameworkConsts.MaxApprovedByLength);
        ApprovedDate = approvedDate;
        Status = LogicalFrameworkStatus.Approved;
    } 

    public void SetProject(Guid projectId)
    {
        ProjectId = projectId;
    }

    public void SetStatus(LogicalFrameworkStatus status)
    {
        Status = status;
    }
}
