using MEALTeam.Projects.DTOs.LogicalFrameworks;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MEALTeam.Projects;
public interface ILogicalFrameworkItemAppService : IApplicationService
{
    Task<LogicalFrameworkItemDto> CreateAsync(CreateLogicalFrameworkItemDto input);
    Task<LogicalFrameworkItemDto> GetAsync(Guid id);
    Task<PagedResultDto<LogicalFrameworkItemDto>> GetListAsync(Guid? logicalFrameworkId, PagedAndSortedResultRequestDto input);
    Task<PagedResultDto<LogicalFrameworkItemDto>> GetAllByProjectIdAsync(Guid projectId, PagedAndSortedResultRequestDto input);
    Task<PagedResultDto<LogicalFrameworkItemDto>> GetAllActivityByProjectIdAsync(Guid projectId, PagedAndSortedResultRequestDto input);
    Task<LogicalFrameworkItemDto> UpdateAsync(Guid id, UpdateLogicalFrameworkItemDto input);
    Task DeleteAsync(Guid id);
}
