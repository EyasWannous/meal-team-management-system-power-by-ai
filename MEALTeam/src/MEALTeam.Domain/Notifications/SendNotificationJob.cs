using System;
using System.Threading.Tasks;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.DependencyInjection;
using MEALTeam.Notifications;
using Volo.Abp.Domain.Repositories;

namespace MEALTeam.Notifications;

public class SendNotificationJob : AsyncBackgroundJob<SendNotificationJobArgs>, ITransientDependency
{
    private readonly IRepository<NotificationOutbox, Guid> _notificationOutboxRepository;
    private readonly NotificationOutboxManager _notificationManager;
    private readonly UserNotificationManager _userNotificationManager;

    public SendNotificationJob(
        NotificationOutboxManager notificationManager,
        IRepository<NotificationOutbox, Guid> notificationOutboxRepository,
        UserNotificationManager userNotificationManager)
    {
        _notificationManager = notificationManager;
        _notificationOutboxRepository = notificationOutboxRepository;
        _userNotificationManager = userNotificationManager;
    }

    public override async Task ExecuteAsync(SendNotificationJobArgs args)
    {
        var notification = await _notificationOutboxRepository.GetAsync(x => 
            x.Id == args.NotificationId && 
            (
                x.Status != NotificationStatus.Failed ||
                x.Status != NotificationStatus.Sent
            )
        );

        var newNotification = await _notificationManager.SendAsync(notification);
        await _userNotificationManager.SyncFromOutboxAsync(newNotification);
    }
}
