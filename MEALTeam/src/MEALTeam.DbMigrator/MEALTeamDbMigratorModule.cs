using MEALTeam.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace MEALTeam.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(MEALTeamEntityFrameworkCoreModule),
    typeof(MEALTeamApplicationContractsModule)
)]
public class MEALTeamDbMigratorModule : AbpModule
{
}
