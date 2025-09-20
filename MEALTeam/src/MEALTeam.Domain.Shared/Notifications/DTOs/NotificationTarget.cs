using System.Collections.Generic;

namespace MEALTeam.Notifications.DTOs;

public class NotificationTarget
{
    public string Token { get; set; } // Single device
    public List<string> Tokens { get; set; } // Multiple devices
    public string Topic { get; set; } // Topic
    public string Condition { get; set; } // Complex condition
}
