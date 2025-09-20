using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEALTeam.Reports;
public class GenerateReportJobArgs
{
    public Guid ReportId { get; set; }
    public Guid ProjectId { get; set; }
}
