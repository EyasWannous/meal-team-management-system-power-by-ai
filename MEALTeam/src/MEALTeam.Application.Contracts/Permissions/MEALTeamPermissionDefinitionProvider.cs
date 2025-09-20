using MEALTeam.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace MEALTeam.Permissions;

public class MEALTeamPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(MEALTeamPermissions.GroupName);

        //Define your own permissions here. Example:
        //myGroup.AddPermission(MEALTeamPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<MEALTeamResource>(name);
    }
}
