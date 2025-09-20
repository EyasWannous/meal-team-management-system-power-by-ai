using MEALTeam.Projects.LogicalFrameworks.Indicators;
using System;

namespace MEALTeam.Projects.DTOs.Indicators;

public class CreateIndicatorDto
{
    public Guid ProjectId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public IndicatorType Type { get; set; }
    public IndicatorUnit Unit { get; set; }
    public int? Baseline { get; set; }
    public int? Target { get; set; }
    public MeasurementFrequency FrequencyOfMeasurement { get; set; }
}
