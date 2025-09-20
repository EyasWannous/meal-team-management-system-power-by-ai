using MEALTeam.Projects;
using System;
using Volo.Abp.Domain.Entities.Auditing;


//enum FeedbackClass
//{
//    Positive,
//    Neutral,
//    Negative,
//    NotUrgent,
//    Urgent
//}

namespace MEALTeam.Feedbacks;

public class Feedback : FullAuditedAggregateRoot<Guid>
{
    public string Content { get; private set; }
    public FeedbackPriority? Priority { get; private set; }
    public FeedbackCategory? Category { get; private set; }
    public DateTime DateReceived { get; private set; }
    public Guid ProjectId { get; private set; }
    public bool IsBeneficiary { get; private set; } = false;
    public Guid? VolunteerId { get; private set; }
    public string? Classification { get; private set; }
    #region

    public Project Project { get; private set; }

    #endregion

    private Feedback() {  }

    public Feedback(Guid id, string content, FeedbackPriority? priority, FeedbackCategory? category, DateTime dateReceived, Guid projectId, Guid? volunteerId) : base(id)
    {
        Content = content;
        Priority = priority;
        Category = category;
        DateReceived = dateReceived;
        ProjectId = projectId;
        VolunteerId = volunteerId;
        IsBeneficiary = volunteerId == Guid.Empty || volunteerId is null;
    }

    public void Update(
        string content,
        FeedbackPriority? priority,
        FeedbackCategory? category,
        DateTime dateReceived,
        Guid projectId,
        Guid? volunteerId)
    {
        Content = content;
        Priority = priority;
        Category = category;
        DateReceived = dateReceived;
        ProjectId = projectId;
        VolunteerId = volunteerId ?? VolunteerId;
        IsBeneficiary = volunteerId == Guid.Empty || volunteerId is null;
    }

    public void SetClassification(string @class)
    {
        if (Classification is null)
            Classification = @class;
    }

    public void SetUrgencyForNegative(string urgency)
    {
        if(Classification is not null && Classification.Contains(' ') is false)
            Classification += ' ' + urgency;
    }

    public void SetPriority(FeedbackPriority priority)
    {
        Priority = priority;
    }
}
