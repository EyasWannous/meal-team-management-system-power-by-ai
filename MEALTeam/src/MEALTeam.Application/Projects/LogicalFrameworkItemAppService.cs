using AutoMapper.Internal.Mappers;
using MEALTeam.Projects.DTOs.LogicalFrameworks;
using MEALTeam.Projects.LogicalFrameworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace MEALTeam.Projects;
public class LogicalFrameworkItemAppService : ApplicationService, ILogicalFrameworkItemAppService
{
    private readonly IRepository<LogicalFrameworkItem, Guid> _logicalFrameworkItemRepository;
    //private readonly IRepository<LogicalFramework, Guid> _logicalFrameworkRepository;
    private readonly IRepository<Project, Guid> _projectRepository;

    public LogicalFrameworkItemAppService(
        IRepository<LogicalFrameworkItem, Guid> logicalFrameworkItemRepository,
        IRepository<LogicalFramework, Guid> logicalFrameworkRepository,
        IRepository<Project, Guid> projectRepository)
    {
        _logicalFrameworkItemRepository = logicalFrameworkItemRepository;
        //_logicalFrameworkRepository = logicalFrameworkRepository;
        _projectRepository = projectRepository;
    }

    public async Task<LogicalFrameworkItemDto> CreateAsync(CreateLogicalFrameworkItemDto input)
    {
        var project = await _projectRepository.GetAsync(input.ProjectId);

        //await CheckLogicalFrameworkExistsAsync(project.LogicalFrameworkId.Value);

        var item = new LogicalFrameworkItem(
            GuidGenerator.Create(),
            input.ProjectId,
            input.Type,
            input.Name,
            input.Status,
            input.Description,
            input.StartDate,
            input.EndDate,
            input.ParentId
        );

        var created = await _logicalFrameworkItemRepository.InsertAsync(item);
        return ObjectMapper.Map<LogicalFrameworkItem, LogicalFrameworkItemDto>(created);
    }

    public async Task<LogicalFrameworkItemDto> GetAsync(Guid id)
    {
        var item = await _logicalFrameworkItemRepository.GetAsync(id);
        return ObjectMapper.Map<LogicalFrameworkItem, LogicalFrameworkItemDto>(item);
    }

    public async Task<PagedResultDto<LogicalFrameworkItemDto>> GetListAsync(Guid? logicalFrameworkId, PagedAndSortedResultRequestDto input)
    {
        var query = await _logicalFrameworkItemRepository.GetQueryableAsync();
        if (logicalFrameworkId is not null)
        {
            query = query.Where(x => x.ProjectId == logicalFrameworkId);
        }

        var totalCount = await AsyncExecuter.CountAsync(query);
        query = query.OrderByDescending(x => x.CreationTime)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var items = await AsyncExecuter.ToListAsync(query);
        var dtos = ObjectMapper.Map<List<LogicalFrameworkItem>, List<LogicalFrameworkItemDto>>(items);

        return new PagedResultDto<LogicalFrameworkItemDto>(totalCount, dtos);
    }

    public async Task<LogicalFrameworkItemDto> UpdateAsync(Guid id, UpdateLogicalFrameworkItemDto input)
    {
        var item = await _logicalFrameworkItemRepository.GetAsync(id);
        item.UpdateName(input.Name);
        item.UpdateDescription(input.Description);

        var updated = await _logicalFrameworkItemRepository.UpdateAsync(item);
        return ObjectMapper.Map<LogicalFrameworkItem, LogicalFrameworkItemDto>(updated);
    }

    public async Task DeleteAsync(Guid id)
    {
        var item = await _logicalFrameworkItemRepository.GetAsync(id);
        if (item.Children.Any())
        {
            throw new BusinessException("MEALTeam:CannotDeleteItemWithChildren");
        }
        await _logicalFrameworkItemRepository.DeleteAsync(id);
    }   

    //private async Task CheckLogicalFrameworkExistsAsync(Guid logicalFrameworkId)
    //{
    //    if (!await _logicalFrameworkRepository.AnyAsync(lf => lf.Id == logicalFrameworkId))
    //    {
    //        throw new BusinessException("MEALTeam:LogicalFrameworkNotFound");
    //    }
    //}

    public async Task<PagedResultDto<LogicalFrameworkItemDto>> GetAllByProjectIdAsync(Guid projectId, PagedAndSortedResultRequestDto input)
    {
        var project = await _projectRepository.GetAsync(projectId);

        //var logicalFramework = await GetLogicalFrameworkByProjectIdAsync(projectId);

        //if (logicalFramework is null)
        //{
        //    throw new BusinessException("MEALTeam:LogicalFrameworkDoesNotExist");
        //}

        var query = await _logicalFrameworkItemRepository.GetQueryableAsync();
        query = query.Where(x => x.ProjectId == project.Id);

        var totalCount = await AsyncExecuter.CountAsync(query);
        query = query.OrderBy(x => x.CreationTime)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var items = await AsyncExecuter.ToListAsync(query);
        var dtos = ObjectMapper.Map<List<LogicalFrameworkItem>, List<LogicalFrameworkItemDto>>(items);

        return new PagedResultDto<LogicalFrameworkItemDto>(totalCount, dtos);
    }

    public async Task<PagedResultDto<LogicalFrameworkItemDto>> GetAllActivityByProjectIdAsync(Guid projectId, PagedAndSortedResultRequestDto input)
    {
        var project = await _projectRepository.GetAsync(projectId);

        //var logicalFramework = await GetLogicalFrameworkByProjectIdAsync(projectId);

        //if (logicalFramework is null)
        //{
        //    throw new BusinessException("MEALTeam:LogicalFrameworkDoesNotExist");
        //}

        var query = await _logicalFrameworkItemRepository.GetQueryableAsync();
        query = query.Where(x => x.ProjectId == project.Id && x.Type == LogicalFrameworkItemType.Activity);

        var totalCount = await AsyncExecuter.CountAsync(query);
        query = query.OrderByDescending(x => x.CreationTime)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var items = await AsyncExecuter.ToListAsync(query);
        var dtos = ObjectMapper.Map<List<LogicalFrameworkItem>, List<LogicalFrameworkItemDto>>(items);

        return new PagedResultDto<LogicalFrameworkItemDto>(totalCount, dtos);
    }

    //private async Task<LogicalFramework?> GetLogicalFrameworkByProjectIdAsync(Guid projectId)
    //{
    //    var query = await _logicalFrameworkRepository.GetQueryableAsync();
    //    query = query.Where(x => x.ProjectId == projectId);
    //    return query.ToList().FirstOrDefault();
    //}
}