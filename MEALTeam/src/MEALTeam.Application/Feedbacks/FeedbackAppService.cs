using MEALTeam.Notifications;
using MEALTeam.Projects;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace MEALTeam.Feedbacks;
public class FeedbackAppService : CrudAppService<
    Feedback,
    FeedbackDto,
    Guid,
    PagedAndSortedResultRequestDto,
    CreateUpdateFeedbackDto>,
    IFeedbackAppService
{
    private readonly IRepository<Feedback, Guid> _feedbackRepository;
    private readonly IRepository<Project, Guid> _projectRepository;
    private readonly IRepository<IdentityUser, Guid> _userRepository;
    private readonly IBackgroundJobManager _backgroundJobManager;
    private readonly string _ananymousSubmitterName = "Anonymous (Beneficiary)";

    public FeedbackAppService(
        IRepository<Feedback, Guid> feedbackRepository,
        IRepository<IdentityUser, Guid> userRepository,
        IRepository<Project, Guid> projectRepository,
        IBackgroundJobManager backgroundJobManager)
        : base(feedbackRepository)
    {
        _feedbackRepository = feedbackRepository;
        _userRepository = userRepository;
        _projectRepository = projectRepository;
        _backgroundJobManager = backgroundJobManager;
    }

    public override async Task<FeedbackDto> CreateAsync(CreateUpdateFeedbackDto input)
    {
        var project = await _projectRepository.GetAsync(input.ProjectId);

        var feedback = new Feedback(
            GuidGenerator.Create(),
            input.Content,
            input.Priority,
            input.Category,
            input.DateReceived ?? Clock.Now,
            project.Id,
            null
        );

        await _feedbackRepository.InsertAsync(feedback);

        await _backgroundJobManager.EnqueueAsync(
            new FeedbackClassificationJobArgs { FeedbackId = feedback.Id }
        );

        return ObjectMapper.Map<Feedback, FeedbackDto>(feedback);
    }

    [Authorize(Roles = "Monitoring Member")]
    public async Task<FeedbackDto> CreateMonitorFeedbackAsync(CreateUpdateFeedbackDto input)
    {
        var project = await _projectRepository.GetAsync(input.ProjectId);

        var feedback = new Feedback(
            GuidGenerator.Create(),
            input.Content,
            input.Priority,
            input.Category,
            input.DateReceived ?? Clock.Now,
            input.ProjectId,
            CurrentUser.Id
        );

        await _feedbackRepository.InsertAsync(feedback);

        await _backgroundJobManager.EnqueueAsync(
            new FeedbackClassificationJobArgs { FeedbackId = feedback.Id }
        );

        return ObjectMapper.Map<Feedback, FeedbackDto>(feedback);
    }

    public override async Task<PagedResultDto<FeedbackDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        var query = await _feedbackRepository.WithDetailsAsync(x => x.Project);
        var totalCount = await AsyncExecuter.CountAsync(query);

        query = ApplySorting(query, input);
        query = ApplyPaging(query, input);

        var feedbacks = await AsyncExecuter.ToListAsync(query);
        var feedbackDtos = new List<FeedbackDto>();

        foreach (var feedback in feedbacks)
        {
            var dto = ObjectMapper.Map<Feedback, FeedbackDto>(feedback);
            if (!feedback.IsBeneficiary && feedback.VolunteerId != Guid.Empty && feedback.VolunteerId is not null)
            {
                var user = await _userRepository.FindAsync(feedback.VolunteerId.Value);
                dto.SubmitterName = user?.Name ?? user?.UserName;
            }
            else
            {
                dto.SubmitterName = _ananymousSubmitterName;
            }
            feedbackDtos.Add(dto);
        }

        return new PagedResultDto<FeedbackDto>(
            totalCount,
            feedbackDtos
        );
    }

    public override async Task<FeedbackDto> GetAsync(Guid id)
    {
        var feedback = await _feedbackRepository.FindAsync(id);
        var dto = ObjectMapper.Map<Feedback, FeedbackDto>(feedback);

        if (!feedback.IsBeneficiary && feedback.VolunteerId != Guid.Empty)
        {
            var user = await _userRepository.FindAsync(feedback.VolunteerId.Value);
            dto.SubmitterName = user.Name ?? user.UserName;
        }
        else
        {
            dto.SubmitterName = _ananymousSubmitterName;
        }

        return dto;
    }

    public async Task<PagedResultDto<FeedbackDto>> GetFeedbacksByProjectAsync(Guid projectId, PagedAndSortedResultRequestDto input)
    {
        var query = await _feedbackRepository.GetQueryableAsync();
        query = query.Where(f => f.ProjectId == projectId);

        var totalCount = await AsyncExecuter.CountAsync(query);
        query = ApplySorting(query, input);
        query = ApplyPaging(query, input);

        var feedbacks = await AsyncExecuter.ToListAsync(query);
        var feedbackDtos = new List<FeedbackDto>();

        foreach (var feedback in feedbacks)
        {
            var dto = ObjectMapper.Map<Feedback, FeedbackDto>(feedback);
            if (!feedback.IsBeneficiary && feedback.VolunteerId != Guid.Empty)
            {
                var user = await _userRepository.GetAsync(feedback.VolunteerId.Value);
                dto.SubmitterName = user.Name ?? user.UserName;
            }
            else
            {
                dto.SubmitterName = _ananymousSubmitterName;
            }
            feedbackDtos.Add(dto);
        }

        return new PagedResultDto<FeedbackDto>(
            totalCount,
            feedbackDtos
        );
    }

    public override async Task<FeedbackDto> UpdateAsync(Guid id, CreateUpdateFeedbackDto input)
    {
        var feedback = await _feedbackRepository.GetAsync(id);

        feedback.Update(
            content: Check.NotNullOrWhiteSpace(input.Content, nameof(input.Content)),
            priority: input.Priority,
            category: input.Category,
            dateReceived: input.DateReceived ?? feedback.DateReceived,
            projectId: input.ProjectId,
            volunteerId: null
        );

        await _feedbackRepository.UpdateAsync(feedback);
        return ObjectMapper.Map<Feedback, FeedbackDto>(feedback);
    }

    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync(id);
        await _feedbackRepository.DeleteAsync(id);
    }

    private async Task CheckDeletePolicyAsync(Guid id)
    {
        var feedback = await _feedbackRepository.GetAsync(id);
        if (feedback.Priority == FeedbackPriority.Critical)
        {
            throw new UserFriendlyException("Cannot delete feedback with Critical priority.");
        }
    }
}