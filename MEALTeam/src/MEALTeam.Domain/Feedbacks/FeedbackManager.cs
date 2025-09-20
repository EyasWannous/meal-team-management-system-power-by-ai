using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace MEALTeam.Feedbacks;

public class FeedbackManager : DomainService
{
    private readonly IRepository<Feedback, Guid> _repository;

    public FeedbackManager(IRepository<Feedback, Guid> repository)
    {
        _repository = repository;
    }
}



