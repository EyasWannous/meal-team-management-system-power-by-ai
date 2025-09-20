using MEALTeam.Notifications.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace MEALTeam.Notifications;

public class NotificationOutboxManager : DomainService
{
    private readonly IRepository<NotificationOutbox, Guid> _outboxRepository;
    private readonly IFirebaseNotificationService _firebaseService;
    private readonly IBackgroundJobManager _backgroundJobManager;

    public NotificationOutboxManager(
        IRepository<NotificationOutbox, Guid> outboxRepository,
        IFirebaseNotificationService firebaseService,
        IBackgroundJobManager backgroundJobManager)
    {
        _outboxRepository = outboxRepository;
        _firebaseService = firebaseService;
        _backgroundJobManager = backgroundJobManager;
    }

    public async Task<NotificationOutbox> CreateAsync(
        NotificationType type,
        string title,
        string body,
        string source,
        IEnumerable<string>? targetTokens = null,
        string? targetToken = null,
        string? targetTopic = null,
        string? targetCondition = null,
        Dictionary<string, string>? data = null,
        TimeSpan? timeToLive = null,
        NotificationPriority priority = NotificationPriority.DEFAULT,
        string? imageUrl = null,
        string? icon = null,
        string? clickAction = null)
    {
        var notification = new NotificationOutbox(
            id: Guid.NewGuid(),
            type: type,
            title: title,
            body: body,
            source: source,
            targetType: ResolveTargetType(targetTokens, targetToken, targetTopic, targetCondition),
            targetToken: targetToken,
            targetTopic: targetTopic,
            targetCondition: targetCondition,
            targetTokens: targetTokens,
            data: data,
            timeToLive: timeToLive,
            priority: priority,
            imageUrl: imageUrl,
            icon: icon,
            clickAction: clickAction
        );

        await _outboxRepository.InsertAsync(notification);

        await _backgroundJobManager.EnqueueAsync(
            new SendNotificationJobArgs { NotificationId = notification.Id }
        );

        return notification;
    }

    public async Task<NotificationOutbox> SendAsync(NotificationOutbox notification)
    {
        notification.MarkAsProcessing();
        await _outboxRepository.UpdateAsync(notification);

        try
        {
            var request = new NotificationRequest
            {
                Target = new NotificationTarget
                {
                    Token = notification.TargetToken,
                    Topic = notification.TargetTopic,
                    Condition = notification.TargetCondition,
                    Tokens = notification.TargetTokens
                },
                Message = new NotificationMessage
                {
                    Title = notification.Title,
                    Body = notification.Body,
                    ImageUrl = notification.ImageUrl,
                    Icon = notification.Icon,
                    ClickAction = notification.ClickAction,
                    Data = notification.Data
                },
                Priority = notification.Priority,
                TimeToLive = notification.TimeToLive
            };

            var response = await _firebaseService.SendNotificationAsync(request);

            if (response.IsSuccess)
            {
                notification.MarkAsSent(
                    response.ResponseId,
                    response.SuccessCount,
                    response.FailureCount,
                    response.FailedTokens
                );
            }
            else
            {
                notification.MarkAsFailed(response.Message);
            }
        }
        catch (Exception ex)
        {
            notification.MarkAsFailed(ex.Message);
        }

        return await _outboxRepository.UpdateAsync(notification);
    }

    private static string ResolveTargetType(
        IEnumerable<string>? tokens,
        string? token,
        string? topic,
        string? condition)
    {
        if (tokens is not null) return "multicast";
        if (!string.IsNullOrWhiteSpace(token)) return "token";
        if (!string.IsNullOrWhiteSpace(topic)) return "topic";
        if (!string.IsNullOrWhiteSpace(condition)) return "condition";
        return "unknown";
    }
}
