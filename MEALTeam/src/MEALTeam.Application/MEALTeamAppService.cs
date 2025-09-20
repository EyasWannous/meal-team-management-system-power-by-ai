using MEALTeam.Localization;
using Volo.Abp.Application.Services;

namespace MEALTeam;

/* Inherit your application services from this class.
 */
public abstract class MEALTeamAppService : ApplicationService
{
    protected MEALTeamAppService()
    {
        LocalizationResource = typeof(MEALTeamResource);
    }
}
