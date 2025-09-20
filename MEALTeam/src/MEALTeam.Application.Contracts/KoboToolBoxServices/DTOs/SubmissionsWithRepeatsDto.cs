using System.Collections.Generic;

namespace MEALTeam.KoboToolBoxServices.DTOs;

public class SubmissionsWithRepeatsDto
{
    public Dictionary<string, object> MainData { get; set; } = [];
    public Dictionary<string, List<Dictionary<string, object>>> Repeats { get; set; } = [];
}
