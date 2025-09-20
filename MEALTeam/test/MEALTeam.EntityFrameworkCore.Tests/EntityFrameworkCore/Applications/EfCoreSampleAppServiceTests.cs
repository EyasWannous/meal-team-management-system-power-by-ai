using MEALTeam.Samples;
using Xunit;

namespace MEALTeam.EntityFrameworkCore.Applications;

[Collection(MEALTeamTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<MEALTeamEntityFrameworkCoreTestModule>
{

}
