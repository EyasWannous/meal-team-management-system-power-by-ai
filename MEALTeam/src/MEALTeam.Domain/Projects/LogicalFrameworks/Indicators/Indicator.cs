using System;
using System.Collections.Generic;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Guids;

namespace MEALTeam.Projects.LogicalFrameworks.Indicators;

public class Indicator : FullAuditedEntity<Guid>
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public IndicatorType Type { get; set; }
    public IndicatorUnit Unit { get; set; }
    public int? Baseline { get; set; }
    public int? Target { get; set; }
    public MeasurementFrequency FrequencyOfMeasurement { get; set; }
    public Guid ProjectId { get; set; }

    public IReadOnlyList<IndicatorValue> IndicatorValues => _indicatorValues.AsReadOnly();
    private readonly List<IndicatorValue> _indicatorValues = [];

    private Indicator() { }

    public Indicator(
        Guid id,
        Guid projectId,
        string name,
        string? description,
        IndicatorType type,
        IndicatorUnit unit,
        int? baseline,
        int? target,
        MeasurementFrequency frequencyOfMeasurement)
        : base(id)
    {
        ProjectId = Check.NotNull(projectId, nameof(projectId));
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), IndicatorConsts.MaxNameLength);
        Description = Check.Length(description, nameof(description), IndicatorConsts.MaxDescriptionLength);
        Type = type;
        Unit = unit;
        Baseline = baseline;
        Target = target;
        FrequencyOfMeasurement = frequencyOfMeasurement;
    }

    public void Update(
        string name,
        string? description,
        IndicatorType type,
        IndicatorUnit unit,
        int? baseline,
        int? target,
        MeasurementFrequency frequencyOfMeasurement)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), IndicatorConsts.MaxNameLength);
        Description = Check.Length(description, nameof(description), IndicatorConsts.MaxDescriptionLength);
        Type = type;
        Unit = unit;
        Baseline = baseline;
        Target = target;
        FrequencyOfMeasurement = frequencyOfMeasurement;
    }

    public IndicatorValue AddValue(DateTime measurementDate, int value, Guid collectedByUserId, string? notes)
    {
        var indicatorValue = new IndicatorValue(new Guid(), Id, measurementDate, value, collectedByUserId, notes);
        _indicatorValues.Add(indicatorValue);
        return indicatorValue;
    }
}