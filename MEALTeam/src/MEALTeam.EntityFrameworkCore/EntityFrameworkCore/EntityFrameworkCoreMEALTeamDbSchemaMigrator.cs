using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MEALTeam.Data;
using Volo.Abp.DependencyInjection;

namespace MEALTeam.EntityFrameworkCore;

public class EntityFrameworkCoreMEALTeamDbSchemaMigrator
    : IMEALTeamDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreMEALTeamDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the MEALTeamDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<MEALTeamDbContext>()
            .Database
            .MigrateAsync();
    }
}
