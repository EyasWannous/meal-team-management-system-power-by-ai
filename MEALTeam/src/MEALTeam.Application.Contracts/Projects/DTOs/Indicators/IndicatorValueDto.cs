using System;
using Volo.Abp.Application.Dtos;

namespace MEALTeam.Projects.DTOs.Indicators;

public class IndicatorValueDto : EntityDto<Guid>
{
    public DateTime MeasurementDate { get; set; }
    public int Value { get; set; }
    public string? Notes { get; set; }
    public Guid IndicatorId { get; set; }
    public Guid CollectedByUserId { get; set; }
}
