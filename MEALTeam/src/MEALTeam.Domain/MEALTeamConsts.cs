using Volo.Abp.Identity;

namespace MEALTeam;

public static class MEALTeamConsts
{
    public const string DbTablePrefix = "MEALTeam";
    public const string? DbSchema = null;
    public const string AdminEmailDefaultValue = IdentityDataSeedContributor.AdminEmailDefaultValue;
    public const string AdminPasswordDefaultValue = IdentityDataSeedContributor.AdminPasswordDefaultValue;
}
