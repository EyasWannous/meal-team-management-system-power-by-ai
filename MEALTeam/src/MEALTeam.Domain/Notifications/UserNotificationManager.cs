using MEALTeam.Notifications.DTOs;
using MEALTeam.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Identity;
using Volo.Abp.Timing;

namespace MEALTeam.Notifications;

public class UserNotificationManager : DomainService
{
    private readonly UserDeviceTokenManager _deviceTokenManager;
    private readonly NotificationOutboxManager _outboxManager;
    private readonly IRepository<UserNotificationOutbox, Guid> _userNotificationRepository;
    private readonly IRepository<NotificationOutbox, Guid> _outboxRepository;
    private readonly IClock _clock;
    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly IIdentityRoleRepository _identityRoleRepository;

    public UserNotificationManager(
        UserDeviceTokenManager deviceTokenManager,
        NotificationOutboxManager outboxManager,
        IRepository<UserNotificationOutbox, Guid> userNotificationRepository,
        IClock clock,
        IRepository<NotificationOutbox, Guid> outboxRepository,
        IIdentityUserRepository identityUserRepository,
        IIdentityRoleRepository identityRoleRepository)
    {
        _deviceTokenManager = deviceTokenManager;
        _outboxManager = outboxManager;
        _userNotificationRepository = userNotificationRepository;
        _clock = clock;
        _outboxRepository = outboxRepository;
        _identityUserRepository = identityUserRepository;
        _identityRoleRepository = identityRoleRepository;
    }

    /// <summary>
    /// Sends a notification to a single user by creating:
    /// - an Outbox entry (token or multicast based on user's devices)
    /// - a UserNotification entry linked to the outbox
    /// </summary>
    public async Task<UserNotificationOutbox> NotifyUserAsync(
        Guid userId,
        NotificationType type,
        string title,
        string body,
        string source,
        Dictionary<string, string>? data = null,
        TimeSpan? timeToLive = null,
        NotificationPriority priority = NotificationPriority.DEFAULT,
        string? imageUrl = null,
        string? icon = null,
        string? clickAction = null)
    {
        // 1) Get active devices for the user
        var devices = await _deviceTokenManager.GetUserDevicesAsync(userId);
        var tokens = devices
            .Select(d => d.FCMDeviceToken)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct()
            .ToList();

        // 2) Prepare payload data (safely add userId if not present)
        var effectiveData = data is null
            ? []
            : new Dictionary<string, string>(data);

        if (!effectiveData.ContainsKey("userId"))
            effectiveData["userId"] = userId.ToString();

        // 3) If no tokens: still create a UserNotification (no outbox). Caller can inspect this.
        if (tokens.Count is 0)
        {
            var userNotificationNoDevices = new UserNotificationOutbox(
                id: GuidGenerator.Create(),
                userId: userId,
                notificationOutboxId: Guid.Empty, // no outbox created
                notificationType: type
            );
            await _userNotificationRepository.InsertAsync(userNotificationNoDevices);
            return userNotificationNoDevices;
        }

        // 4) Create an outbox for this user (single token vs multicast)
        NotificationOutbox outbox;

        if (tokens.Count is 1)
        {
            outbox = await _outboxManager.CreateAsync(
                type: type,
                title: title,
                body: body,
                source: source,
                targetToken: tokens[0],
                data: effectiveData,
                timeToLive: timeToLive,
                priority: priority,
                imageUrl: imageUrl,
                icon: icon,
                clickAction: clickAction
            );
        }
        else
        {
            outbox = await _outboxManager.CreateAsync(
                type: type,
                title: title,
                body: body,
                source: source,
                targetTokens: tokens,
                data: effectiveData,
                timeToLive: timeToLive,
                priority: priority,
                imageUrl: imageUrl,
                icon: icon,
                clickAction: clickAction
            );
        }

        // 5) Create the per-user tracking record linked to the outbox
        var userNotification = new UserNotificationOutbox(
            id: GuidGenerator.Create(),
            userId: userId,
            notificationOutboxId: outbox.Id,
            notificationType: type
        );

        await _userNotificationRepository.InsertAsync(userNotification);
        return userNotification;
    }

    /// <summary>
    /// Sends the same notification to multiple users.
    /// Creates one Outbox per user (so results can be mapped back cleanly).
    /// </summary>
    public async Task<List<UserNotificationOutbox>> NotifyUsersAsync(
        IEnumerable<Guid> userIds,
        NotificationType type,
        string title,
        string body,
        string source,
        Dictionary<string, string>? data = null,
        TimeSpan? timeToLive = null,
        NotificationPriority priority = NotificationPriority.DEFAULT,
        string? imageUrl = null,
        string? icon = null,
        string? clickAction = null)
    {
        var results = new List<UserNotificationOutbox>();

        foreach (var userId in userIds.Distinct())
        {
            var un = await NotifyUserAsync(
                userId: userId,
                type: type,
                title: title,
                body: body,
                source: source,
                data: data,
                timeToLive: timeToLive,
                priority: priority,
                imageUrl: imageUrl,
                icon: icon,
                clickAction: clickAction
            );

            results.Add(un);
        }

        return results;
    }


    /// <summary>
    /// Syncs UserNotification rows from a terminal NotificationOutbox result.
    /// Call this at the end of the send job.
    /// </summary>
    public async Task SyncFromOutboxAsync(NotificationOutbox outbox)
    {
        // Only act on terminal states
        if (outbox.Status != NotificationStatus.Sent &&
            outbox.Status != NotificationStatus.Failed)
        {
            return;
        }

        var linked = await _userNotificationRepository.GetListAsync(x => x.NotificationOutboxId == outbox.Id);
        if (linked is null || linked.Count is 0)
            return;

        // Compute per-outbox success:
        // - token: success if Sent
        // - multicast: success if Sent and NOT all tokens failed (>=1 success)
        // - topic/condition: treat Sent as success; cannot compute per-user delivery
        bool success = outbox.Status is NotificationStatus.Sent;

        if (success && outbox.TargetTokens is { Count: > 0 })
        {
            var failed = outbox.FailedTokens ?? [];
            // if all targeted tokens are in failed, then no device succeeded
            var allFailed = outbox.TargetTokens.All(t => failed.Contains(t, StringComparer.OrdinalIgnoreCase));
            success = !allFailed;
        }

        // Failure reason (best-effort, keeps it readable)
        string? reason = null;
        if (!success)
        {
            if (!string.IsNullOrWhiteSpace(outbox.ErrorMessage))
            {
                reason = outbox.ErrorMessage;
            }
            else if ((outbox.FailedTokens?.Count ?? 0) > 0)
            {
                reason = "Failed tokens: " + string.Join(", ", outbox.FailedTokens!);
            }
            else
            {
                reason = "Delivery failed.";
            }
        }

        var completedAt = outbox.ProcessedAt ?? _clock.Now;

        // Idempotent update: skip rows already completed
        foreach (var u in linked.Where(u => !u.Success.HasValue || !u.CompletionDateTime.HasValue))
        {
            u.MarkCompleted(success, reason, _clock, completedAt);
            await _userNotificationRepository.UpdateAsync(u);
        }
    }

    /// <summary>
    /// Optional helper to sync user notifications from an outbox result.
    /// Call this after the send job updates the outbox status.
    /// </summary>
    public async Task SyncFromOutboxAsync(Guid outboxId)
    {
        var outbox = await _outboxRepository.GetAsync(outboxId);
        var linked = await _userNotificationRepository.GetListAsync(x => x.NotificationOutboxId == outboxId);
        if (linked.Count is 0) return;

        // NOTE: UserNotification has private setters; add domain methods to update status if needed.
        // Suggested domain methods (to add on UserNotification):
        //   void MarkCompleted(bool success, string? reason, DateTime? atUtc)
        //
        // Then use:
        // var success = outbox.Status == NotificationStatus.Sent && ((outbox.SuccessCount ?? 0) > 0 || (outbox.FailureCount ?? 0) == 0);
        // foreach (var u in linked)
        //     u.MarkCompleted(success, outbox.ErrorMessage, outbox.ProcessedAt);
        //
        // await _userNotificationRepository.UpdateManyAsync(linked);
    }

    public async Task CreateNotificationForSpecificUsersInProjectAsync(Guid projectId, string title, string body)
    {
        var roles = await _identityRoleRepository.GetListAsync();
        
        var mealManagerRole = roles.Single(x => x.Name == "MEAL Manager");
        var adminRole = roles.Single(x => x.Name == "admin");

        var mealManagerIds = await _identityUserRepository.GetUserIdListByRoleIdAsync(mealManagerRole.Id);
        var adminRoleIds = await _identityUserRepository.GetUserIdListByRoleIdAsync(adminRole.Id);

        var newNotificationOutbox = new NotificationOutbox(GuidGenerator.Create(), NotificationType.FCM, title, body, "Feedbacks");

        await _outboxRepository.InsertAsync(newNotificationOutbox);

        var newUserNotifications = new List<UserNotificationOutbox>();
        foreach (var userId in mealManagerIds.Concat(adminRoleIds))
            newUserNotifications .Add(new UserNotificationOutbox(GuidGenerator.Create(), userId, newNotificationOutbox.Id, NotificationType.FCM));

        await _userNotificationRepository.InsertManyAsync(newUserNotifications);
    }


}
