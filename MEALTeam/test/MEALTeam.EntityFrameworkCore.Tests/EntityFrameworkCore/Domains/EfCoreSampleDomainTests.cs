using MEALTeam.Samples;
using Xunit;

namespace MEALTeam.EntityFrameworkCore.Domains;

[Collection(MEALTeamTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<MEALTeamEntityFrameworkCoreTestModule>
{

}
