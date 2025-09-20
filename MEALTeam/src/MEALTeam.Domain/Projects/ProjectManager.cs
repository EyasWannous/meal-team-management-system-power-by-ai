using MEALTeam.Projects.LogicalFrameworks;
using MEALTeam.Projects.LogicalFrameworks.Activities;
using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace MEALTeam.Projects;

public class ProjectManager : DomainService
{
    private readonly IRepository<Project, Guid> _projectRepository;
    private readonly IRepository<LogicalFramework, Guid> _logicalFrameworkRepository;
    private readonly IRepository<LogicalFrameworkItem, Guid> _logicalFrameworkItemRepository;

    public ProjectManager(
        IRepository<Project, Guid> projectRepository,
        IRepository<LogicalFramework, Guid> logicalFrameworkRepository,
        IRepository<LogicalFrameworkItem, Guid> logicalFrameworkItemRepository)
    {
        _projectRepository = projectRepository;
        _logicalFrameworkRepository = logicalFrameworkRepository;
        _logicalFrameworkItemRepository = logicalFrameworkItemRepository;
    }

    public async Task CreateProjectAsync(
        string name,
        DateTime startDate,
        DateTime endDate,
        ProjectStatus status = ProjectStatus.Active,
        ProjectPriority priority = ProjectPriority.Medium,
        string? description = null,
        string? location = null)
    {
        var project = new Project(GuidGenerator.Create(), name, startDate, endDate, status, priority, description, location);

        await _projectRepository.InsertAsync(project);
    }

    //public async Task<LogicalFramework> CreateLogicalFrameworkForProjectAsync(
    //    Guid projectId,
    //    LogicalFrameworkStatus? status = null,
    //    string? approvedBy = null,
    //    DateTime? approvedDate = null)
    //{
    //    var project = await _projectRepository.GetAsync(projectId);

    //    var logFrame = new LogicalFramework(
    //        Guid.NewGuid(),
    //        projectId,
    //        status ?? LogicalFrameworkStatus.Draft,
    //        approvedBy,
    //        approvedDate);

    //    await _logicalFrameworkRepository.InsertAsync(logFrame);

    //    project.SetLogicalFramework(logFrame.Id);
    //    await _projectRepository.UpdateAsync(project);

    //    return logFrame;
    //}

    public async Task<LogicalFrameworkItem> AddItemToLogicalFrameworkAsync(
        Guid logicalFrameworkId,
        string name,
        ActivityStatus status,
        LogicalFrameworkItemType type,
        string? description,
        DateTime? startDate,
        DateTime? endDate,
        Guid? parentId = null)
    {
        var item = LogicalFrameworkItem.Create(logicalFrameworkId, type, name, status, description, startDate, endDate, parentId);
        await _logicalFrameworkItemRepository.InsertAsync(item);
        return item;
    }
}


