using MEALTeam.Projects.DTOs.Indicators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MEALTeam.Projects;

public interface IIndicatorAppService : IApplicationService
{
    Task<IndicatorDto> CreateAsync(CreateIndicatorDto input);
    Task<IndicatorDto> UpdateAsync(Guid id, UpdateIndicatorDto input);
    Task DeleteAsync(Guid id);
    Task<IndicatorDto> GetAsync(Guid id);
    Task<PagedResultDto<IndicatorDto>> GetListAsync(PagedAndSortedResultRequestDto input);
    Task<PagedResultDto<IndicatorDto>> GetListByProjectIdAsync(Guid id, PagedAndSortedResultRequestDto input);
    Task<IndicatorValueDto> AddIndicatorValueAsync(Guid indicatorId, CreateIndicatorValueDto input);
    Task<List<IndicatorValueDto>> GetIndicatorValuesAsync(Guid indicatorId);
}