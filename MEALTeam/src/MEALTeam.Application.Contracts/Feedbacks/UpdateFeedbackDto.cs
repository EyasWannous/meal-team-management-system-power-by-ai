namespace MEALTeam.Feedbacks;

public class UpdateFeedbackDto
{
    public string Content { get; set; }
    public FeedbackType Type { get; set; }
    public FeedbackPriority? Priority { get; set; }
    public FeedbackCategory? Category { get; set; }
}
