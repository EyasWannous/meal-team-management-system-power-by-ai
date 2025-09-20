using System;
using Volo.Abp.Application.Dtos;

namespace MEALTeam.Feedbacks;

public class GetFeedbackListDto : PagedAndSortedResultRequestDto
{
    public Guid? ProjectId { get; set; }
    public FeedbackType? Type { get; set; }
    public FeedbackPriority? Priority { get; set; }
    public FeedbackCategory? Category { get; set; }
    public bool? IsBeneficiary { get; set; }
}
