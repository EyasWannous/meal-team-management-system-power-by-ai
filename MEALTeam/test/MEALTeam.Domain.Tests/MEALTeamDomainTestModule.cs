using Volo.Abp.Modularity;

namespace MEALTeam;

[DependsOn(
    typeof(MEALTeamDomainModule),
    typeof(MEALTeamTestBaseModule)
)]
public class MEALTeamDomainTestModule : AbpModule
{

}
