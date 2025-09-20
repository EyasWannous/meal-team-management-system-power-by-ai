using System;
using System.Collections.Generic;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Values;

namespace MEALTeam.Projects.LogicalFrameworks.Indicators;

public class IndicatorValue : Entity<Guid>
{
    public DateTime MeasurementDate { get; set; }
    public int Value { get; set; }
    public string? Notes { get; set; }
    public Guid IndicatorId { get; set; }
    public Indicator Indicator { get; set; }
    public Guid CollectedByUserId { get; set; }

    private IndicatorValue() { }

    public IndicatorValue(
        Guid id,
        Guid indicatorId,
        DateTime measurementDate,
        int value,
        Guid collectedByUserId,
        string? notes)
        : base(id)
    {
        IndicatorId = Check.NotNull(indicatorId, nameof(indicatorId));
        MeasurementDate = measurementDate;
        Value = value;
        CollectedByUserId = Check.NotNull(collectedByUserId, nameof(collectedByUserId));
        Notes = Check.Length(notes, nameof(notes), IndicatorValueConsts.MaxNotesLength);
    }
}


