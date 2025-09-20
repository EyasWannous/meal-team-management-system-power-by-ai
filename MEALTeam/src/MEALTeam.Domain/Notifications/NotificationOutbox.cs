using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;
using MEALTeam.Notifications.DTOs;

namespace MEALTeam.Notifications;

public class NotificationOutbox : FullAuditedEntity<Guid>
{
    // Core notification content
    public NotificationType Type { get; private set; }
    public string Title { get; private set; }
    public string Body { get; private set; }
    public string? ImageUrl { get; private set; }
    public string? Icon { get; private set; }
    public string? ClickAction { get; private set; }

    // Target
    public string? TargetType { get; private set; } // token, topic, condition, multicast
    public string? TargetToken { get; private set; }
    public string? TargetTopic { get; private set; }
    public string? TargetCondition { get; private set; }
    public List<string> TargetTokens { get; private set; } = [];

    // Additional data
    public Dictionary<string, string> Data { get; private set; } = [];
    public NotificationPriority Priority { get; private set; } = NotificationPriority.DEFAULT;
    public TimeSpan? TimeToLive { get; private set; }

    // Delivery status
    public NotificationStatus Status { get; private set; }
    public int RetryCount { get; private set; }
    public int MaxRetries { get; private set; } = 3;
    public DateTime? ProcessedAt { get; private set; }
    public DateTime? LastRetryAt { get; private set; }
    public string? ResponseId { get; private set; }
    public string? ErrorMessage { get; private set; }

    // For batch sends
    public int? SuccessCount { get; private set; }
    public int? FailureCount { get; private set; }
    public List<string> FailedTokens { get; private set; } = [];

    // Tracing
    public string Source { get; private set; }

    private NotificationOutbox() { }

    public NotificationOutbox(
        Guid id,
        NotificationType type,
        string title,
        string body,
        string source,
        string? targetType = null,
        string? targetToken = null,
        string? targetTopic = null,
        string? targetCondition = null,
        IEnumerable<string>? targetTokens = null,
        Dictionary<string, string>? data = null,
        TimeSpan? timeToLive = null,
        NotificationPriority priority = NotificationPriority.DEFAULT,
        string? imageUrl = null,
        string? icon = null,
        string? clickAction = null)
        : base(id)
    {
        Type = type;
        Title = title;
        Body = body;
        Source = source;

        TargetType = targetType;
        TargetToken = targetToken;
        TargetTopic = targetTopic;
        TargetCondition = targetCondition;

        if (targetTokens is not null)
            TargetTokens = [.. targetTokens];

        if (data is not null)
            Data = new Dictionary<string, string>(data);

        Priority = priority;
        TimeToLive = timeToLive;
        ImageUrl = imageUrl;
        Icon = icon;
        ClickAction = clickAction;

        Status = NotificationStatus.Pending;
        RetryCount = 0;
    }

    public void MarkAsProcessing()
    {
        Status = NotificationStatus.Processing;
        LastRetryAt = DateTime.UtcNow;
        RetryCount++;
    }

    public void MarkAsSent(
        string responseId,
        int? successCount = null,
        int? failureCount = null,
        IEnumerable<string>? failedTokens = null)
    {
        Status = NotificationStatus.Sent;
        ProcessedAt = DateTime.UtcNow;
        ResponseId = responseId;
        SuccessCount = successCount;
        FailureCount = failureCount;

        if (failedTokens is not null)
            FailedTokens = [.. failedTokens];
    }

    public void MarkAsFailed(string errorMessage)
    {
        Status = RetryCount < MaxRetries ? NotificationStatus.Retrying : NotificationStatus.Failed;
        ErrorMessage = errorMessage;
        LastRetryAt = DateTime.UtcNow;
    }
}
