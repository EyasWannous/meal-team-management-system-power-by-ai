using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace MEALTeam.Evaluations;

public class EvaluationManager : DomainService
{
    private readonly IRepository<Evaluation, Guid> _evaluationRepository;

    public EvaluationManager(IRepository<Evaluation, Guid> evaluationRepository)
    {
        _evaluationRepository = evaluationRepository;
    }

    public async Task<Evaluation> CreateAsync(
        Guid projectId,
        Guid responsibleUserId,
        EvaluationType type,
        DateTime startDate,
        DateTime endDate,
        EvaluationStatus status,
        EvaluationMethodology? methodology = null)
    {
        var evaludation = new Evaluation(
            GuidGenerator.Create(),
            projectId,
            type,
            startDate,
            endDate,
            status,
            responsibleUserId,
            methodology
        );
        
        return await _evaluationRepository.InsertAsync(evaludation);
    }
}



