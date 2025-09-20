using MEALTeam.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace MEALTeam.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class MEALTeamController : AbpControllerBase
{
    protected MEALTeamController()
    {
        LocalizationResource = typeof(MEALTeamResource);
    }
}
