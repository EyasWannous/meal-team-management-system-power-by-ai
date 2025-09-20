using System;

namespace MEALTeam.Projects.DTOs.Indicators;

public class CreateIndicatorValueDto
{
    public DateTime MeasurementDate { get; set; }
    public int Value { get; set; }
    public string? Notes { get; set; }
}
