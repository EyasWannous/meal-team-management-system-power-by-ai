
using MEALTeam.KoboToolBoxClients;
using MEALTeam.Notifications;
using MEALTeam.Projects;
using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace MEALTeam.Reports;

public class ReportManager : DomainService
{
    private readonly IRepository<Report, Guid> _repository;
    private readonly IRepository<Project, Guid> _projectRepository;
    private readonly IKoboToolBoxClient _koboToolBoxClient;
    private readonly IBackgroundJobManager _backgroundJobManager;

    public ReportManager(IRepository<Report, Guid> repository, IBackgroundJobManager backgroundJobManager, IRepository<Project, Guid> projectRepository, IKoboToolBoxClient koboToolBoxClient)
    {
        _repository = repository;
        _backgroundJobManager = backgroundJobManager;
        _projectRepository = projectRepository;
        _koboToolBoxClient = koboToolBoxClient;
    }

    public async Task<Report> CreateAsync(
        Guid projectId,
        string title,
        string? filePath = null)
    {
        var report = new Report(GuidGenerator.Create(), projectId, title, null);

        var savedReport = await _repository.InsertAsync(report);

        await _backgroundJobManager.EnqueueAsync(
            new GenerateReportJobArgs { ProjectId = projectId, ReportId = report.Id },
            priority: BackgroundJobPriority.High
        );

        return savedReport;
    }

    public async Task<Report> GenerateReportAsync(Guid reportId, Guid projectId)
    {
        var project = await _projectRepository.GetAsync(projectId);

        if (project.FormId is null)
            throw new BusinessException("There is no form associated to this project");

        var reportPath = await _koboToolBoxClient.RunMealSurveyPipelineAsync(project.FormId);

        var report = await _repository.GetAsync(reportId);

        report.SetFilePath(reportPath);

        return await _repository.UpdateAsync(report);
    }
}



