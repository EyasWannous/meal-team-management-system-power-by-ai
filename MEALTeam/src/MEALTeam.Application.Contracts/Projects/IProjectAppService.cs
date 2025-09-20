using MEALTeam.KoboToolBoxClients.DTOs;
using MEALTeam.Projects.DTOs;
using MEALTeam.Projects.DTOs.Projects;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Identity;

namespace MEALTeam.Projects;

public interface IProjectAppService : IApplicationService
{
    Task<ProjectDto> CreateAsync(CreateProjectDto input);
    Task<ProjectDto> GetAsync(Guid id);
    Task<PagedResultDto<ProjectDto>> GetListAsync(PagedAndSortedResultRequestDto input);
    Task<ProjectDto> UpdateAsync(Guid id, UpdateProjectDto input);
    Task DeleteAsync(Guid id);
    Task<ProjectDto> AddUserAsync(Guid id, AddProjectUserDto input);
    Task<ProjectDto> ChangeStatusAsync(Guid id, ProjectStatus status);
    Task<PagedResultDto<ProjectDto>> GetFinishedListAsync(PagedAndSortedResultRequestDto input);
    Task<List<IdentityUserDto>> GetProjectManagersAsync();
    Task<ProjectDto> AssignProjectManagerAsync(Guid id, AddProjectUserDto input);
    Task AssignForm(Guid id, string formId);
    Task<List<ReportDto>> GetReportsAsync(Guid projectId);
    Task<ReportDto> GenerateReportAsync(Guid projectId, string reportTitle);
    Task<List<IdentityUserDto>> GetAllMonitorsAsync();
    Task<List<IdentityUserDto>> GetMonitorsAsync(Guid id);
    Task<FormInfo> GetFormOfProjectAsync(Guid projectId);
    Task<ProjectDto> RemoveUserAsync(Guid id, AddProjectUserDto input);
    Task<ProjectWithSurveyDto> GetWithSurveyAsync(Guid id);
}
