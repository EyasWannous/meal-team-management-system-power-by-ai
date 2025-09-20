using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace MEALTeam.Data;

/* This is used if database provider does't define
 * IMEALTeamDbSchemaMigrator implementation.
 */
public class NullMEALTeamDbSchemaMigrator : IMEALTeamDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
