using MEALTeam.Notifications.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MEALTeam.Notifications;

public interface IFirebaseNotificationService
{
    Task<NotificationResponse> SendNotificationAsync(NotificationRequest request);
    Task<NotificationResponse> SendToTopicAsync(string topic, NotificationMessage message, NotificationPriority priority = NotificationPriority.DEFAULT);
    Task<NotificationResponse> SendToDeviceAsync(string deviceToken, NotificationMessage message, NotificationPriority priority = NotificationPriority.DEFAULT);
    Task<NotificationResponse> SendToDevicesAsync(List<string> deviceTokens, NotificationMessage message, NotificationPriority priority = NotificationPriority.DEFAULT);
    Task<NotificationResponse> SendToConditionAsync(string condition, NotificationMessage message, NotificationPriority priority = NotificationPriority.DEFAULT);
    Task SubscribeToTopicAsync(string topic, List<string> deviceTokens);
    Task UnsubscribeFromTopicAsync(string topic, List<string> deviceTokens);
}
