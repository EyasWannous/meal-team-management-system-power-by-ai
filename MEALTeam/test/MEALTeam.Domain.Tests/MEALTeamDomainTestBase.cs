using Volo.Abp.Modularity;

namespace MEALTeam;

/* Inherit from this class for your domain layer tests. */
public abstract class MEALTeamDomainTestBase<TStartupModule> : MEALTeamTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
