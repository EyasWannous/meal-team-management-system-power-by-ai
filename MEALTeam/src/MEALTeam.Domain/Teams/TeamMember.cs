using System;
using System.Collections.Generic;
using Volo.Abp;
using Volo.Abp.Domain.Values;

namespace MEALTeam.Teams;

public class TeamMember : ValueObject
{
    public Guid TeamId { get; private set; }
    public Guid UserId { get; private set; }
    public string Role { get; private set; }
    public TeamMemberStatus Status { get; private set; }
    public string? Permissions { get; private set; } //TODO: check if we need it null or not

    private TeamMember()
    {
    }

    public TeamMember(
        Guid teamId,
        Guid userId,
        string role,
        string? permissions = null,
        TeamMemberStatus status = TeamMemberStatus.Active)
    {
        TeamId = teamId;
        
        UserId = Check.NotNull(userId, nameof(userId));
        
        SetRole(role);
        
        Permissions = permissions;
        Status = status;
    }

    public void SetRole(string role)
    {
        Role = Check.NotNullOrWhiteSpace(role, nameof(role), TeamConsts.MaxRoleLength);
    }

    public void Activate()
    {
        Status = TeamMemberStatus.Active;
    }

    public void Deactivate()
    {
        Status = TeamMemberStatus.Inactive;
    }

    public void Suspend()
    {
        Status = TeamMemberStatus.Suspended;
    }

    public void UpdateRole(string newRole)
    {
        SetRole(newRole);
    }

    public void UpdatePermissions(string? permissions)
    {
        Permissions = permissions;
    }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return TeamId;
        yield return UserId;
        yield return Role;
        yield return Status;
        yield return Permissions ?? string.Empty;
    }
}
