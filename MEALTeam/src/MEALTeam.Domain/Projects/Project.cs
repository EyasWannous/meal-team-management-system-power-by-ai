
using System;
using System.Collections.Generic;
using System.Linq;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp;
using MEALTeam.Users;
using Volo.Abp.Identity;

namespace MEALTeam.Projects;

public class    Project : FullAuditedAggregateRoot<Guid>
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public ProjectStatus Status { get; private set; }
    public string? Location { get; private set; }
    public Guid? ProjectManagerId { get; private set; }
    public IdentityUser ProjectManager { get; private set; }
    public ProjectPriority Priority { get; private set; }
    public string? Category { get; private set; }
    public int? TargetBeneficiaries { get; private set; }
    public string? Objectives { get; private set; }
    public string? ExpectedOutcomes { get; private set; }
    public string? FormId { get; private set; }
    public IReadOnlyList<ProjectUser> ProjectUsers => _projectUsers.AsReadOnly();
    private List<ProjectUser> _projectUsers = [];

    private Project() { }

    public Project(
        Guid id,
        string name,
        DateTime startDate,
        DateTime endDate,
        ProjectStatus status = ProjectStatus.Active,
        ProjectPriority priority = ProjectPriority.Medium,
        string? description = null,
        string? location = null,
        Guid? projectManagerId = null
        )
        : base(id)
    {
        SetName(name);
        SetDates(startDate, endDate);

        Description = description;
        Location = location;

        Status = status;
        Priority = priority;

        ProjectManagerId = projectManagerId;
    }

    public void SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), ProjectConsts.MaxNameLength);
    }

    public void SetDates(DateTime startDate, DateTime endDate)
    {
        if (endDate <= startDate)
            throw new BusinessException(MEALTeamDomainErrorCodes.ProjectEndDateMustBeAfterStartDate);

        StartDate = startDate;
        EndDate = endDate;
    }

    public ProjectUser AddUser(Guid userId, DateTime? assignedDate = null)
    {
        Check.NotNull(userId, nameof(userId));

        if (ProjectUsers.Any(pu => pu.UserId == userId))
        {
            throw new BusinessException(MEALTeamDomainErrorCodes.UserAlreadyAssignedToProject);
        }

        var projectUser = new ProjectUser(
            Id,
            userId,
            assignedDate ?? DateTime.Now
        );

        _projectUsers.Add(projectUser);
        return projectUser;
    }

    public void RemoveUsers(List<Guid> ids)
    {
        _projectUsers = _projectUsers.Where(x => !ids.Contains(x.Id)).ToList();
    }

    public void Start()
    {
        if (Status is not ProjectStatus.Planning && Status is not ProjectStatus.OnHold)
            throw new BusinessException(MEALTeamDomainErrorCodes.InvalidProjectStatusTransition);

        Status = ProjectStatus.Active;
    }

    public void PutOnHold()
    {
        if (Status is not ProjectStatus.Active)
            throw new BusinessException(MEALTeamDomainErrorCodes.InvalidProjectStatusTransition);

        Status = ProjectStatus.OnHold;
    }

    public void Complete()
    {
        if (Status is not ProjectStatus.Active)
            throw new BusinessException(MEALTeamDomainErrorCodes.InvalidProjectStatusTransition);

        Status = ProjectStatus.Completed;
    }

    public void Cancel()
    {
        if (Status is ProjectStatus.Completed)
            throw new BusinessException(MEALTeamDomainErrorCodes.InvalidProjectStatusTransition);

        Status = ProjectStatus.Cancelled;
    }

    public void UpdateProjectManager(Guid? projectManagerId)
    {
        ProjectManagerId = projectManagerId;
    }

    public bool IsActive()
    {
        return Status is ProjectStatus.Active;
    }

    public bool IsCompleted()
    {
        return Status is ProjectStatus.Completed;
    }

    public int GetDurationInDays()
    {
        return (EndDate - StartDate).Days;
    }

    public void SetPriority(ProjectPriority priority)
    {
        Priority = priority;
    }

    public void SetDescription(string description)
    {
        Description = description;
    }

    public void SetLocation(string location)
    {
        Location = location;
    }

    public void SetProjectManager(Guid projectManagerId)
    {
        ProjectManagerId = projectManagerId;
    }

    public void SetForm(string id)
    {
        FormId = id;
    }
}