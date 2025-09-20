namespace MEALTeam;

public static class MEALTeamDomainErrorCodes
{
    /* You can add your business exception error codes here, as constants */

    // Team-related errors
    public const string UserAlreadyTeamMember = "MEALTeam:UserAlreadyTeamMember";
    public const string TeamMaxMembersReached = "MEALTeam:TeamMaxMembersReached";
    public const string UserNotTeamMember = "MEALTeam:UserNotTeamMember";

    // Project-related errors
    public const string UserAlreadyAssignedToProject = "MEALTeam:UserAlreadyAssignedToProject";
    public const string ProjectEndDateMustBeAfterStartDate = "MEALTeam:ProjectEndDateMustBeAfterStartDate";
    public const string InvalidProjectStatusTransition = "MEALTeam:InvalidProjectStatusTransition";
    public const string InvalidTimeAllocation = "MEALTeam:InvalidTimeAllocation";

    // User-related errors
    public const string InvalidUserStatus = "MEALTeam:InvalidUserStatus";
}
