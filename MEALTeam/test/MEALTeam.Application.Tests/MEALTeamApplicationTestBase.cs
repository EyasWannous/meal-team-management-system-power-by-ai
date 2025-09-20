using Volo.Abp.Modularity;

namespace MEALTeam;

public abstract class MEALTeamApplicationTestBase<TStartupModule> : MEALTeamTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
