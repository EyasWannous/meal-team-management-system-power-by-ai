using System;
using System.Collections.Generic;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace MEALTeam.Evaluations;

public class Evaluation : FullAuditedAggregateRoot<Guid>
{
    public EvaluationType Type { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public EvaluationStatus Status { get; private set; }
    public EvaluationMethodology? Methodology { get; private set; } //TODO: nullable?
    public Guid ProjectId { get; private set; }
    public Guid ResponsibleUserId { get; private set; }

    public IReadOnlyList<EvaluationFinding> EvaluationFindings => _evaluationFindings.AsReadOnly();
    private readonly List<EvaluationFinding> _evaluationFindings = [];

    private Evaluation() { }

    internal Evaluation(
        Guid id,
        Guid projectId,
        EvaluationType type,
        DateTime startDate,
        DateTime endDate,
        EvaluationStatus status,
        Guid responsibleUserId,
        EvaluationMethodology? methodology = null)
        : base(id)
    {
        ProjectId = Check.NotNull(projectId, nameof(projectId));
        Type = type;

        StartDate = startDate;
        EndDate = endDate;

        if (EndDate < StartDate)
            throw new BusinessException(MEALTeamDomainErrorCodes.ProjectEndDateMustBeAfterStartDate);

        Status = status;
        ResponsibleUserId = responsibleUserId;

        Methodology = methodology;
    }

    public EvaluationFinding AddFinding(
        FindingType findingType,
        string description,
        string recommendation,
        FindingPriority priority,
        string responsiblePerson)
    {
        var findings = new EvaluationFinding(
            Id,
            findingType,
            description,
            recommendation,
            priority,
            responsiblePerson
        );

        _evaluationFindings.Add(findings);

        return findings;
    }
}