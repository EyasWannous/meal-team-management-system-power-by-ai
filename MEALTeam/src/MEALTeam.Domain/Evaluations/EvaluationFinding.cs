using System;
using System.Collections.Generic;
using Volo.Abp;
using Volo.Abp.Domain.Values;

namespace MEALTeam.Evaluations;

public class EvaluationFinding : ValueObject
{
    public FindingType FindingType { get; private set; }
    public string Description { get; private set; }
    public string Recommendation { get; private set; } //TODO
    public FindingPriority Priority { get; private set; }
    public string ResponsiblePerson { get; private set; } //TODO
    public Guid EvaluationId { get; private set; }

    private EvaluationFinding() { }

    public EvaluationFinding(
        Guid evaluationId,
        FindingType findingType,
        string description,
        string recommendation,
        FindingPriority priority,
        string responsiblePerson)
    {
        EvaluationId = Check.NotNull(evaluationId, nameof(evaluationId));

        FindingType = findingType;
        
        Description = Check.NotNullOrWhiteSpace(description, nameof(description));
        Recommendation = Check.NotNullOrWhiteSpace(recommendation, nameof(recommendation));
        
        Priority = priority;
        
        ResponsiblePerson = Check.NotNullOrWhiteSpace(responsiblePerson, nameof(responsiblePerson));
    }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return FindingType;
        yield return Description;
        yield return Recommendation;
        yield return Priority;
        yield return ResponsiblePerson;
        yield return EvaluationId;
    }

}


