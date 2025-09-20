using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MEALTeam.Feedbacks;

public interface IFeedbackAppService : ICrudAppService<
    FeedbackDto,
    Guid,
    PagedAndSortedResultRequestDto,
    CreateUpdateFeedbackDto>
{
    Task<PagedResultDto<FeedbackDto>> GetFeedbacksByProjectAsync(Guid projectId, PagedAndSortedResultRequestDto input);
    Task<FeedbackDto> CreateMonitorFeedbackAsync(CreateUpdateFeedbackDto input);

}