using MEALTeam.KoboToolBoxClients;
using MEALTeam.KoboToolBoxClients.DTOs;
using MEALTeam.Projects.DTOs;
using MEALTeam.Projects.DTOs.Projects;
using MEALTeam.Projects.LogicalFrameworks;
using MEALTeam.Reports;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Timing;
using Volo.Abp.Users;

namespace MEALTeam.Projects;

public class ProjectAppService : ApplicationService, IProjectAppService
{
    private readonly IRepository<Project, Guid> _projectRepository;
    private readonly IRepository<Report, Guid> _reportRepository;
    private readonly ReportManager _reportManager;
    private readonly IIdentityUserRepository _userRepository;
    private readonly IdentityUserManager _userManager;
    private readonly IKoboToolBoxClient _koboToolBoxClient;
    private readonly IClock _clock;
    private readonly IRepository<LogicalFramework, Guid> _logicalFrameworkRepository;
    private readonly IRepository<ProjectUser, Guid> _projectUserRepository;

    public ProjectAppService(IRepository<Project, Guid> projectRepository, IdentityUserManager userManager, IIdentityUserRepository userRepository, IKoboToolBoxClient koboToolBoxClient, IClock clock, IRepository<LogicalFramework, Guid> logicalFrameworkRepository, IRepository<Report, Guid> reportRepository, ReportManager reportManager, IRepository<ProjectUser, Guid> projectUserRepository)
    {
        _projectRepository = projectRepository;
        _userManager = userManager;
        _userRepository = userRepository;
        _koboToolBoxClient = koboToolBoxClient;
        _clock = clock;
        _logicalFrameworkRepository = logicalFrameworkRepository;
        _reportRepository = reportRepository;
        _reportManager = reportManager;
        _projectUserRepository = projectUserRepository;
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<ProjectDto> CreateAsync(CreateProjectDto input)
    {
        var project = new Project(
            GuidGenerator.Create(),
            input.Name,
            input.StartDate,
            input.EndDate,
            input.Status,
            input.Priority,
            input.Description,
            input.Location);

        if (input.ProjectManagerId.HasValue)
        {
            project.UpdateProjectManager(input.ProjectManagerId.Value);
        }
        //TODO
        var logicalFramework = new LogicalFramework(GuidGenerator.Create(), project.Id, LogicalFrameworkStatus.Approved, null, _clock.Now);

        var created = await _projectRepository.InsertAsync(project);
        await _logicalFrameworkRepository.InsertAsync(logicalFramework);

        return ObjectMapper.Map<Project, ProjectDto>(created);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<ProjectDto> GetAsync(Guid id)
    {
        var project = await _projectRepository.GetAsync(id);
        return ObjectMapper.Map<Project, ProjectDto>(project);
    }

    [Authorize(Roles = "admin,MEAL Manager,Monitoring Member")]
    public async Task<ProjectWithSurveyDto> GetWithSurveyAsync(Guid id)
    {
        if (CurrentUser.Roles.Contains("Monitoring Member"))
            await CheckMonitoringMemberInProject(CurrentUser.GetId(), id);

        var project = await _projectRepository.GetAsync(id);

        var projectDto = ObjectMapper.Map<Project, ProjectWithSurveyDto>(project);

        if (!string.IsNullOrWhiteSpace(project.FormId))
        {
            var kobo = await _koboToolBoxClient.GetFormSubmissionUrlAsync(project.FormId);

            projectDto.Url = kobo.Links.Url;
            projectDto.OfflineUrl = kobo.Links.OfflineUrl;
            projectDto.PreviewUrl = kobo.Links.PreviewUrl;
            projectDto.SurveyName = kobo.Name;
        }

        return projectDto;
    }

    [Authorize(Roles = "admin,MEAL Manager,Monitoring Member")]
    public async Task<PagedResultDto<ProjectDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        var query = await _projectRepository.WithDetailsAsync(x => x.ProjectUsers);

        if (CurrentUser.Roles.Contains("Monitoring Member"))
        {
            query = query.Where(x => x.ProjectUsers.Any(x => x.UserId == CurrentUser.GetId()));
        }

        var totalCount = await AsyncExecuter.CountAsync(query);

        query = query.OrderBy(x => x.CreationTime)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var items = await AsyncExecuter.ToListAsync(query);
        var dtos = ObjectMapper.Map<List<Project>, List<ProjectDto>>(items);

        return new PagedResultDto<ProjectDto>(totalCount, dtos);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<ProjectDto> UpdateAsync(Guid id, UpdateProjectDto input)
    {
        var project = await _projectRepository.GetAsync(id);

        project.SetName(input.Name);
        project.SetDates(input.StartDate, input.EndDate);
        project.UpdateProjectManager(input.ProjectManagerId);

        project.SetPriority(input.Priority);
        project.SetDescription(input.Description);
        project.SetLocation(project.Location);

        var updated = await _projectRepository.UpdateAsync(project);
        return ObjectMapper.Map<Project, ProjectDto>(updated);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task DeleteAsync(Guid id)
    {
        await _projectRepository.DeleteAsync(id);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<ProjectDto> AddUserAsync(Guid id, AddProjectUserDto input)
    {
        var query = await _projectRepository.WithDetailsAsync(x => x.ProjectUsers);

        query = query.Where(x => x.Id == id);

        var project = await AsyncExecuter.SingleAsync(query);

        if (project.ProjectUsers.Any(x => x.Id == input.UserId))
            throw new Exception("MonitorIsAlreadyInThisProject");

        var projectUser = project.AddUser(input.UserId, input.AssignedDate);

        var updated = await _projectRepository.UpdateAsync(project);

        return ObjectMapper.Map<Project, ProjectDto>(updated);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<ProjectDto> AssignProjectManagerAsync(Guid id, AddProjectUserDto input)
    {
        var project = await _projectRepository.GetAsync(id);

        var user = await _userRepository.GetAsync(input.UserId);

        var roles = await _userManager.GetRolesAsync(user);

        if (!roles.Contains("Project Manager"))
        {
            throw new BusinessException("MEAL:UserIsNotAProjectManager");
        }

        project.SetProjectManager(input.UserId);

        var updated = await _projectRepository.UpdateAsync(project);

        return ObjectMapper.Map<Project, ProjectDto>(updated);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<ProjectDto> RemoveUserAsync(Guid id, AddProjectUserDto input)
    {
        var user = await _userRepository.GetAsync(input.UserId);

        var project = await _projectRepository.GetAsync(id);

        var query = await _projectUserRepository.GetQueryableAsync();

        query = query.Where(x => x.UserId == input.UserId && x.ProjectId == id);

        var relations = await AsyncExecuter.ToListAsync(query);

        await _projectUserRepository.DeleteManyAsync(relations.Select(x => x.Id));

        return ObjectMapper.Map<Project, ProjectDto>(project);
    }



    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<ProjectDto> ChangeStatusAsync(Guid id, ProjectStatus status)
    {
        var project = await _projectRepository.GetAsync(id);

        switch (status)
        {
            case ProjectStatus.Active:
                project.Start();
                break;
            case ProjectStatus.OnHold:
                project.PutOnHold();
                break;
            case ProjectStatus.Completed:
                project.Complete();
                break;
            case ProjectStatus.Cancelled:
                project.Cancel();
                break;
            default:
                throw new BusinessException("MEALTeam:InvalidProjectStatus");
        }

        var updated = await _projectRepository.UpdateAsync(project);
        return ObjectMapper.Map<Project, ProjectDto>(updated);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<PagedResultDto<ProjectDto>> GetFinishedListAsync(PagedAndSortedResultRequestDto input)
    {
        var query = await _projectRepository.GetQueryableAsync();
        query = query.Where(x => x.Status == ProjectStatus.Cancelled || x.Status == ProjectStatus.Completed);
        var totalCount = await AsyncExecuter.CountAsync(query);

        query = query.OrderBy(x => x.CreationTime)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var items = await AsyncExecuter.ToListAsync(query);
        var dtos = ObjectMapper.Map<List<Project>, List<ProjectDto>>(items);

        return new PagedResultDto<ProjectDto>(totalCount, dtos);
    }


    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<List<IdentityUserDto>> GetProjectManagersAsync()
    {
        var users = await _userRepository.GetListByNormalizedRoleNameAsync("PROJECT MANAGER");

        return ObjectMapper.Map<List<IdentityUser>, List<IdentityUserDto>>(users);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<List<IdentityUserDto>> GetAllMonitorsAsync()
    {
        var monitors = await _userRepository.GetListByNormalizedRoleNameAsync("MONITORING MEMBER");

        return ObjectMapper.Map<List<IdentityUser>, List<IdentityUserDto>>(monitors);
    }

    public async Task AssignForm(Guid id, string formId)
    {
        var project = await _projectRepository.GetAsync(id);

        //var query = await _projectRepository.GetQueryableAsync();

        //query = query.Where(x => x.FormId == formId);

        //var count = await AsyncExecuter.CountAsync(query);

        //if (count > 0)
        //{
        //    throw new BusinessException("MEAL:FormIsAlreadyAssociatedWithAProject");
        //}

        var forms = await _koboToolBoxClient.ListFormsAsync();

        if (!forms.Any(x => x.Uid == formId))
        {
            throw new BusinessException("MEAL:ThereIsNoSuchFormId");
        }

        project.SetForm(formId);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<FormInfo> GetFormOfProjectAsync(Guid projectId)
    {
        var project = await _projectRepository.GetAsync(projectId);

        if (project.FormId is null)
            throw new EntityNotFoundException(nameof(project.FormId));

        var forms = await _koboToolBoxClient.ListFormsAsync();

        var form = forms.FirstOrDefault(x => x.Uid == project.FormId);
        if (form is null)
            throw new EntityNotFoundException(nameof(project.FormId));

        return form;
    }


    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<ReportDto> GenerateReportAsync(Guid projectId, string reportTitle)
    {
        if (string.IsNullOrWhiteSpace(reportTitle))
            throw new Exception("ReportTitleCanNotBeEmpty");

        var project = await _projectRepository.GetAsync(projectId);

        if (project.FormId is null)
            throw new EntityNotFoundException(nameof(project.FormId));

        var report = await _reportManager.CreateAsync(projectId, reportTitle);

        return ObjectMapper.Map<Report, ReportDto>(report);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<List<ReportDto>> GetReportsAsync(Guid projectId)
    {
        var reports = await _reportRepository.GetListAsync(x => x.ProjectId == projectId);

        return ObjectMapper.Map<List<Report>, List<ReportDto>>(reports);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<List<IdentityUserDto>> GetMonitorsAsync(Guid id)
    {
        var users = new List<IdentityUser>();

        var query = await _projectRepository.WithDetailsAsync(x => x.ProjectUsers);

        query = query.Where(x => x.Id == id);

        var project = await AsyncExecuter.SingleAsync(query);

        var monitors = await _userRepository.GetListByIdsAsync(project.ProjectUsers.Select(x => x.UserId));

        return ObjectMapper.Map<List<IdentityUser>, List<IdentityUserDto>>(monitors);
    }

    private async Task CheckMonitoringMemberInProject(Guid userId, Guid projectId)
    {
        var query = await _projectUserRepository.GetQueryableAsync();

        query = query.Where(x => x.UserId == userId)
            .Where(x => x.ProjectId == projectId);

        if (await AsyncExecuter.AnyAsync(query))
            return;

        throw new EntityNotFoundException(nameof(Project));
    }
}