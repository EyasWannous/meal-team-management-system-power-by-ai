using System.Threading.Tasks;

namespace MEALTeam.Data;

public interface IMEALTeamDbSchemaMigrator
{
    Task MigrateAsync();
}
