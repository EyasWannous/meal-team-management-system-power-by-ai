using AutoMapper.Internal.Mappers;
using MEALTeam.Projects.DTOs.Indicators;
using MEALTeam.Projects.LogicalFrameworks.Indicators;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Users;

namespace MEALTeam.Projects;
public class IndicatorAppService : ApplicationService, IIndicatorAppService
{
    private readonly IRepository<Indicator, Guid> _indicatorRepository;
    private readonly IRepository<IndicatorValue, Guid> _indicatorValueRepository;
    private readonly IRepository<Project, Guid> _projectRepository;

    public IndicatorAppService(
        IRepository<Indicator, Guid> indicatorRepository,
        IRepository<IndicatorValue, Guid> indicatorValueRepository,
        IRepository<Project, Guid> projectRepository)
    {
        _indicatorRepository = indicatorRepository;
        _indicatorValueRepository = indicatorValueRepository;
        _projectRepository = projectRepository;
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<IndicatorDto> CreateAsync(CreateIndicatorDto input)
    {
        var indicator = new Indicator(
            GuidGenerator.Create(),
            input.ProjectId,
            input.Name,
            input.Description,
            input.Type,
            input.Unit,
            input.Baseline,
            input.Target,
            input.FrequencyOfMeasurement
        );

        await _indicatorRepository.InsertAsync(indicator);
        return ObjectMapper.Map<Indicator, IndicatorDto>(indicator);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<IndicatorDto> UpdateAsync(Guid id, UpdateIndicatorDto input)
    {
        var indicator = await _indicatorRepository.GetAsync(id);

        indicator.Update(
            input.Name,
            input.Description,
            input.Type,
            input.Unit,
            input.Baseline,
            input.Target,
            input.FrequencyOfMeasurement
        );

        await _indicatorRepository.UpdateAsync(indicator);
        return ObjectMapper.Map<Indicator, IndicatorDto>(indicator);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task DeleteAsync(Guid id)
    {
        await _indicatorRepository.DeleteAsync(id);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<IndicatorDto> GetAsync(Guid id)
    {
        var indicator = await _indicatorRepository.GetAsync(id);
        return ObjectMapper.Map<Indicator, IndicatorDto>(indicator);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<PagedResultDto<IndicatorDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        var query = await _indicatorRepository.WithDetailsAsync(x => x.IndicatorValues);
        var totalCount = await AsyncExecuter.CountAsync(query);
        var items = await AsyncExecuter.ToListAsync(
            query.OrderBy(input.Sorting ?? "Name")
                 .Skip(input.SkipCount)
                 .Take(input.MaxResultCount));

        return new PagedResultDto<IndicatorDto>(
            totalCount,
            ObjectMapper.Map<List<Indicator>, List<IndicatorDto>>(items)
        );
    }

    [Authorize(Roles = "admin,MEAL Manager,Monitoring Member")]
    public async Task<IndicatorValueDto> AddIndicatorValueAsync(Guid indicatorId, CreateIndicatorValueDto input)
    {
        var indicator = await _indicatorRepository.GetAsync(indicatorId);
        var indicatorValue = indicator.AddValue(
            input.MeasurementDate,
            input.Value,
            CurrentUser.GetId(),
            input.Notes
        );  

        await _indicatorValueRepository.InsertAsync(indicatorValue);
        return ObjectMapper.Map<IndicatorValue, IndicatorValueDto>(indicatorValue);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<List<IndicatorValueDto>> GetIndicatorValuesAsync(Guid indicatorId)
    {
        var query = await _indicatorValueRepository.GetQueryableAsync();
        query = query.Where(x => x.IndicatorId == indicatorId);
        var values = await AsyncExecuter.ToListAsync(query);
        return ObjectMapper.Map<List<IndicatorValue>, List<IndicatorValueDto>>(values);
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task DeleteIndicatorValueAsync(Guid indicatorValueId)
    {
        var value = await _indicatorValueRepository.GetAsync(indicatorValueId);

        await _indicatorValueRepository.DeleteAsync(indicatorValueId);
    }

    [Authorize(Roles = "admin,MEAL Manager,Monitoring Member")]
    public async Task<PagedResultDto<IndicatorDto>> GetListByProjectIdAsync(Guid projectId, PagedAndSortedResultRequestDto input)
    {
        var project = await _projectRepository.GetAsync(projectId);

        var query = await _indicatorRepository.WithDetailsAsync(x => x.IndicatorValues);

        query = query.Where(x => x.ProjectId == projectId);
        
        var totalCount = await AsyncExecuter.CountAsync(query);
        var items = await AsyncExecuter.ToListAsync(
            query.OrderBy(input.Sorting ?? "Name")
                 .Skip(input.SkipCount)
                 .Take(input.MaxResultCount));

        return new PagedResultDto<IndicatorDto>(
            totalCount,
            ObjectMapper.Map<List<Indicator>, List<IndicatorDto>>(items)
        );
    }
}