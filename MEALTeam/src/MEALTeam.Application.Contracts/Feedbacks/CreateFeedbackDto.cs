using System;

namespace MEALTeam.Feedbacks;

public class CreateFeedbackDto
{
    public string Content { get; set; }
    public FeedbackType Type { get; set; }
    public FeedbackPriority? Priority { get; set; }
    public FeedbackCategory? Category { get; set; }
    public Guid ProjectId { get; set; }
}
