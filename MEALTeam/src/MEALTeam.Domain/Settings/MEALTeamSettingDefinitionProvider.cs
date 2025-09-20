using Volo.Abp.Settings;

namespace MEALTeam.Settings;

public class MEALTeamSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(MEALTeamSettings.MySetting1));
    }
}
