using MEALTeam.Projects.LogicalFrameworks.Indicators;
using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace MEALTeam.Projects.DTOs.Indicators;

public class IndicatorDto : EntityDto<Guid>
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public IndicatorType Type { get; set; }
    public IndicatorUnit Unit { get; set; }
    public int? Baseline { get; set; }
    public int? Target { get; set; }
    public MeasurementFrequency FrequencyOfMeasurement { get; set; }
    public Guid ProjectId { get; set; }
    public List<IndicatorValueDto> IndicatorValues { get; set; }
}
