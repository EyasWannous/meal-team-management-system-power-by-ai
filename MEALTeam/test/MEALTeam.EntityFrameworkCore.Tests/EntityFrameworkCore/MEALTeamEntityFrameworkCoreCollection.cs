using Xunit;

namespace MEALTeam.EntityFrameworkCore;

[CollectionDefinition(MEALTeamTestConsts.CollectionDefinitionName)]
public class MEALTeamEntityFrameworkCoreCollection : ICollectionFixture<MEALTeamEntityFrameworkCoreFixture>
{

}
