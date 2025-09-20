//using MEALTeam.Projects.DTOs.LogicalFrameworks;
//using MEALTeam.Projects.LogicalFrameworks;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Volo.Abp;
//using Volo.Abp.Application.Dtos;
//using Volo.Abp.Application.Services;
//using Volo.Abp.Domain.Repositories;
//using Volo.Abp.Timing;
//using Volo.Abp.Users;

//namespace MEALTeam.Projects;
//public class LogicalFrameworkAppService : ApplicationService, ILogicalFrameworkAppService
//{
//    private readonly IRepository<LogicalFramework, Guid> _logicalFrameworkRepository;
//    private readonly IRepository<Project, Guid> _projectRepository;
//    private readonly IClock _clock;

//    public LogicalFrameworkAppService(
//        IRepository<LogicalFramework, Guid> logicalFrameworkRepository,
//        IRepository<Project, Guid> projectRepository,
//        IClock clock)
//    {
//        _logicalFrameworkRepository = logicalFrameworkRepository;
//        _projectRepository = projectRepository;
//        _clock = clock;
//    }

//    public async Task<LogicalFrameworkDto> CreateAsync(CreateLogicalFrameworkDto input)
//    {
//        await CheckProjectExistsAsync(input.ProjectId);

//        var logicalFramework = new LogicalFramework(
//            GuidGenerator.Create(),
//            input.ProjectId,
//            input.Status,
//            input.ApprovedBy,
//            input.ApprovedDate);

//        var created = await _logicalFrameworkRepository.InsertAsync(logicalFramework);
//        return ObjectMapper.Map<LogicalFramework, LogicalFrameworkDto>(created);
//    }

//    public async Task<LogicalFrameworkDto> GetAsync(Guid id)
//    {
//        var logicalFramework = await _logicalFrameworkRepository.GetAsync(id);
//        return ObjectMapper.Map<LogicalFramework, LogicalFrameworkDto>(logicalFramework);
//    }

//    public async Task<PagedResultDto<LogicalFrameworkDto>> GetListAsync(PagedAndSortedResultRequestDto input)
//    {
//        var query = await _logicalFrameworkRepository.GetQueryableAsync();
//        var totalCount = await AsyncExecuter.CountAsync(query);

//        query = query.OrderBy(x => x.CreationTime)
//            .Skip(input.SkipCount)
//            .Take(input.MaxResultCount);

//        var items = await AsyncExecuter.ToListAsync(query);
//        var dtos = ObjectMapper.Map<List<LogicalFramework>, List<LogicalFrameworkDto>>(items);

//        return new PagedResultDto<LogicalFrameworkDto>(totalCount, dtos);
//    }

//    public async Task<LogicalFrameworkDto> UpdateAsync(Guid id, UpdateLogicalFrameworkDto input)
//    {
//        var logicalFramework = await _logicalFrameworkRepository.GetAsync(id);
//        await CheckProjectExistsAsync(input.ProjectId);

//        logicalFramework.SetProject(input.ProjectId);
//        if (!string.IsNullOrWhiteSpace(input.ApprovedBy))
//            logicalFramework.Approve(input.ApprovedBy, input.ApprovedDate ?? _clock.Now);
//        else
//            logicalFramework.SetStatus(input.Status);

//        var updated = await _logicalFrameworkRepository.UpdateAsync(logicalFramework);
//        return ObjectMapper.Map<LogicalFramework, LogicalFrameworkDto>(updated);
//    }

//    public async Task DeleteAsync(Guid id)
//    {
//        await _logicalFrameworkRepository.DeleteAsync(id);
//    }

//    public async Task ApproveAsync(Guid id)
//    {
//        var logicalFramework = await _logicalFrameworkRepository.GetAsync(id);

//        logicalFramework.Approve(CurrentUser.GetId().ToString(), _clock.Now);

//        await _logicalFrameworkRepository.UpdateAsync(logicalFramework);
//    }

//    private async Task CheckProjectExistsAsync(Guid projectId)
//    {
//        if (!await _projectRepository.AnyAsync(p => p.Id == projectId))
//        {
//            throw new BusinessException("MEALTeam:ProjectNotFound");
//        }
//    }
//}