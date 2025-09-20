using MEALTeam.KoboToolBoxClients.DTOs;
using System.Collections.Generic;

namespace MEALTeam.KoboToolBoxServices.DTOs;

public class FormReportsDto
{
    public string Url { get; set; } = string.Empty;
    public int Count { get; set; }
    public List<ReportItem> List { get; set; } = [];
}