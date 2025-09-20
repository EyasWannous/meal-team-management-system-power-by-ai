using MEALTeam.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;

namespace MEALTeam.Reports;
internal class GenerateReportJob : AsyncBackgroundJob<GenerateReportJobArgs>, ITransientDependency
{
    private readonly ReportManager _reportManager;
    private readonly IRepository<Report, Guid> _reportRepository;

    public GenerateReportJob(ReportManager reportManager, IRepository<Report, Guid> reportRepository)
    {
        _reportManager = reportManager;
        _reportRepository = reportRepository;
    }

    public override async Task ExecuteAsync(GenerateReportJobArgs args)
    {
        var report = await _reportRepository.GetAsync(x => x.ProjectId == args.ProjectId && x.Id == args.ReportId);

        await _reportManager.GenerateReportAsync(report.Id, report.ProjectId);
    }
}
