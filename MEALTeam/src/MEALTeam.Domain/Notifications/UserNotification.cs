using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Timing;

namespace MEALTeam.Notifications;

public class UserNotificationOutbox : FullAuditedEntity<Guid>
{
    public Guid UserId { get; private set; }
    public Guid NotificationOutboxId { get; private set; }
    public NotificationType NotificationType { get; private set; }
    public bool? Success { get; private set; }
    public DateTime? CompletionDateTime { get; private set; }
    public string? FailureReason { get; private set; }
    
    private UserNotificationOutbox() { }
    public UserNotificationOutbox(
        Guid id,
        Guid userId,
        Guid notificationOutboxId,
        NotificationType notificationType) 
        : base(id)
    {
        UserId = userId;
        NotificationOutboxId = notificationOutboxId;
        NotificationType = notificationType;
    }

    public void MarkCompleted(bool success, string? failureReason, IClock clock, DateTime? completedAtUtc = null)
    {
        Success = success;
        FailureReason = failureReason;
        CompletionDateTime = completedAtUtc ?? clock.Now;
    }
}
