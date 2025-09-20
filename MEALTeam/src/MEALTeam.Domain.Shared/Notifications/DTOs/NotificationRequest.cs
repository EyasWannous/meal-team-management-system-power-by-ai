using System;

namespace MEALTeam.Notifications.DTOs;

public class NotificationRequest
{
    public NotificationTarget Target { get; set; }
    public NotificationMessage Message { get; set; }
    public NotificationPriority Priority { get; set; } = NotificationPriority.DEFAULT;
    public TimeSpan? TimeToLive { get; set; }
    public bool DryRun { get; set; } = false;
}