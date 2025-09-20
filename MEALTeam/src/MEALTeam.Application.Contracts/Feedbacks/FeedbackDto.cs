using System;
using Volo.Abp.Application.Dtos;

namespace MEALTeam.Feedbacks;

public class FeedbackDto : FullAuditedEntityDto<Guid>
{
    public string Content { get; set; }
    public FeedbackPriority? Priority { get; set; }
    public FeedbackCategory? Category { get; set; }
    public DateTime DateReceived { get; set; }
    public Guid ProjectId { get; set; }
    public bool IsBeneficiary { get; set; }
    public Guid? VolunteerId { get; set; }
    public string? SubmitterName { get; set; }
    public string ProjectName { get; set; }
}