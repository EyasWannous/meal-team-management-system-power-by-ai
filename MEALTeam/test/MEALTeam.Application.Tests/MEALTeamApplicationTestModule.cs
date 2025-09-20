using Volo.Abp.Modularity;

namespace MEALTeam;

[DependsOn(
    typeof(MEALTeamApplicationModule),
    typeof(MEALTeamDomainTestModule)
)]
public class MEALTeamApplicationTestModule : AbpModule
{

}
