using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace MEALTeam.Analyses;

public class AiAnalysis : FullAuditedAggregateRoot<Guid>
{
    public AnalysisType Type { get; private set; }
    public DateTime AnalysisDate { get; private set; }
    public string? Results { get; private set; } //TODO: check if we need this
    public string? Recommendations { get; private set; } //TODO: check if we need this
    public DataSource? DataSource { get; private set; } //TODO: nullable?
    public Guid ProjectId { get; private set; }

    private AiAnalysis() { }

    public AiAnalysis(
        Guid id,
        Guid projectId,
        AnalysisType type,
        DateTime analysisDate,
        string? results = null,
        string? recommendations = null,
        DataSource? dataSource = null) 
        : base(id)
    {
        ProjectId = Check.NotNull(projectId, nameof(projectId));
        
        Type = type;
        AnalysisDate = analysisDate;
        Results = results;
        Recommendations = recommendations;
        DataSource = dataSource;
    }
}


