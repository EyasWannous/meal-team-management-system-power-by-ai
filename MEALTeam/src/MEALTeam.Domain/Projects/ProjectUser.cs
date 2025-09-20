using MEALTeam.Users;
using System;
using System.Collections.Generic;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Values;
using Volo.Abp.Identity;

namespace MEALTeam.Projects;

public class ProjectUser : Entity<Guid>
{
    public Guid ProjectId { get; private set; }
    public Project Project { get; private set; }
    public Guid UserId { get; private set; }
    public IdentityUser User { get; private set; }
    public DateTime? AssignedDate { get; private set; }

    private ProjectUser() { }

    public ProjectUser(
        Guid projectId,
        Guid userId,
        DateTime? assignedDate = null)
    {
        ProjectId = projectId;
        UserId = Check.NotNull(userId, nameof(userId));
        AssignedDate = assignedDate;
    }
}
