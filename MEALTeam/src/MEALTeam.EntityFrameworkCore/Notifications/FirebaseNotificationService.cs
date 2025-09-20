using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using MEALTeam.Notifications.DTOs;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using FCMNotificationPriority = MEALTeam.Notifications.DTOs.NotificationPriority;

namespace MEALTeam.Notifications;

public class FirebaseNotificationService : IFirebaseNotificationService, ITransientDependency
{
    private readonly FirebaseMessaging _messaging;
    private readonly ILogger<FirebaseNotificationService> _logger;

    public FirebaseNotificationService(ILogger<FirebaseNotificationService> logger)
    {
        if (FirebaseApp.DefaultInstance is null)
            throw new InvalidOperationException("FirebaseApp is not initialized. Call FirebaseApp.Create() first.");

        _messaging = FirebaseMessaging.DefaultInstance;
        _logger = logger;
    }

    public async Task<NotificationResponse> SendNotificationAsync(NotificationRequest request)
    {
        try
        {
            var message = CreateFirebaseMessage(request);
            string responseId;

            if (!string.IsNullOrEmpty(request.Target.Token))
            {
                responseId = await _messaging.SendAsync(message, request.DryRun);
            }
            else if (!string.IsNullOrEmpty(request.Target.Topic))
            {
                responseId = await _messaging.SendAsync(message, request.DryRun);
            }
            else if (!string.IsNullOrEmpty(request.Target.Condition))
            {
                responseId = await _messaging.SendAsync(message, request.DryRun);
            }
            else if (request.Target.Tokens is not null && request.Target.Tokens.Count is not 0)
            {
                var multicastMessage = CreateMulticastMessage(request);
                var batchResponse = await _messaging.SendEachForMulticastAsync(multicastMessage, request.DryRun);
                return CreateBatchResponse(batchResponse, request.Target.Tokens);
            }
            else
            {
                throw new ArgumentException("Invalid notification target");
            }

            return new NotificationResponse
            {
                IsSuccess = true,
                Message = "Notification sent successfully",
                ResponseId = responseId,
                SuccessCount = 1,
                FailureCount = 0
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending notification");
            return new NotificationResponse
            {
                IsSuccess = false,
                Message = $"Failed to send notification: {ex.Message}",
                SuccessCount = 0,
                FailureCount = 1
            };
        }
    }

    public async Task<NotificationResponse> SendToTopicAsync(string topic, NotificationMessage message, FCMNotificationPriority priority = FCMNotificationPriority.DEFAULT)
    {
        var request = new NotificationRequest
        {
            Target = new NotificationTarget { Topic = topic },
            Message = message,
            Priority = priority
        };

        return await SendNotificationAsync(request);
    }

    public async Task<NotificationResponse> SendToDeviceAsync(string deviceToken, NotificationMessage message, FCMNotificationPriority priority = FCMNotificationPriority.DEFAULT)
    {
        var request = new NotificationRequest
        {
            Target = new NotificationTarget { Token = deviceToken },
            Message = message,
            Priority = priority
        };

        return await SendNotificationAsync(request);
    }

    public async Task<NotificationResponse> SendToDevicesAsync(List<string> deviceTokens, NotificationMessage message, FCMNotificationPriority priority = FCMNotificationPriority.DEFAULT)
    {
        var request = new NotificationRequest
        {
            Target = new NotificationTarget { Tokens = deviceTokens },
            Message = message,
            Priority = priority
        };

        return await SendNotificationAsync(request);
    }

    public async Task<NotificationResponse> SendToConditionAsync(string condition, NotificationMessage message, FCMNotificationPriority priority = FCMNotificationPriority.DEFAULT)
    {
        var request = new NotificationRequest
        {
            Target = new NotificationTarget { Condition = condition },
            Message = message,
            Priority = priority
        };

        return await SendNotificationAsync(request);
    }

    public async Task SubscribeToTopicAsync(string topic, List<string> deviceTokens)
    {
        try
        {
            var response = await _messaging.SubscribeToTopicAsync(deviceTokens, topic);
            _logger.LogInformation("Topic subscription result: {SuccessCount} successes, {FailureCount} failures",
                response.SuccessCount, response.FailureCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error subscribing to topic {Topic}", topic);
            throw;
        }
    }

    public async Task UnsubscribeFromTopicAsync(string topic, List<string> deviceTokens)
    {
        try
        {
            var response = await _messaging.UnsubscribeFromTopicAsync(deviceTokens, topic);
            _logger.LogInformation("Topic unsubscription result: {SuccessCount} successes, {FailureCount} failures",
                response.SuccessCount, response.FailureCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unsubscribing from topic {Topic}", topic);
            throw;
        }
    }

    private Message CreateFirebaseMessage(NotificationRequest request)
    {
        var message = new Message
        {
            Notification = new FirebaseAdmin.Messaging.Notification
            {
                Title = request.Message.Title,
                Body = request.Message.Body,
                ImageUrl = request.Message.ImageUrl
            },
            Data = request.Message.Data,
            Android = new AndroidConfig
            {
                Priority = ConvertToAndroidPriority(request.Priority),
                TimeToLive = request.TimeToLive
            },
            Apns = new ApnsConfig
            {
                Aps = new Aps
                {
                    ContentAvailable = true,
                    Badge = 1,
                    Sound = "default"
                }
            },
            Webpush = new WebpushConfig
            {
                Headers = new Dictionary<string, string>
                {
                    ["Urgency"] = request.Priority >= FCMNotificationPriority.HIGH ? "high" : "normal"
                }
            }
        };

        // Set target
        if (!string.IsNullOrEmpty(request.Target.Token))
        {
            message.Token = request.Target.Token;
        }
        else if (!string.IsNullOrEmpty(request.Target.Topic))
        {
            message.Topic = request.Target.Topic;
        }
        else if (!string.IsNullOrEmpty(request.Target.Condition))
        {
            message.Condition = request.Target.Condition;
        }

        return message;
    }

    private MulticastMessage CreateMulticastMessage(NotificationRequest request)
    {
        return new MulticastMessage
        {
            Tokens = request.Target.Tokens,
            Notification = new Notification
            {
                Title = request.Message.Title,
                Body = request.Message.Body,
                ImageUrl = request.Message.ImageUrl
            },
            Data = request.Message.Data,
            Android = new AndroidConfig
            {
                Priority = ConvertToAndroidPriority(request.Priority)
            }
        };
    }

    private NotificationResponse CreateBatchResponse(BatchResponse batchResponse, List<string> targetTokens)
    {
        return new NotificationResponse
        {
            IsSuccess = batchResponse.SuccessCount > 0,
            Message = $"Sent {batchResponse.SuccessCount} notifications, {batchResponse.FailureCount} failed",
            SuccessCount = batchResponse.SuccessCount,
            FailureCount = batchResponse.FailureCount,
            FailedTokens = batchResponse.Responses
                .Select((response, index) => new { Response = response, Index = index })
                .Where(x => !x.Response.IsSuccess)
                .Select(x => targetTokens[x.Index])
                .ToList()
        };
    }

    private Priority ConvertToAndroidPriority(FCMNotificationPriority priority)
    {
        return priority >= FCMNotificationPriority.HIGH ? Priority.High : Priority.Normal;
    }
}