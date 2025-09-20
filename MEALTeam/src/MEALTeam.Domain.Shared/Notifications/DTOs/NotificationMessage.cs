using System.Collections.Generic;

namespace MEALTeam.Notifications.DTOs;

public class NotificationMessage
{
    public string Title { get; set; }
    public string Body { get; set; }
    public string ImageUrl { get; set; }
    public string Icon { get; set; }
    public string ClickAction { get; set; }
    public Dictionary<string, string> Data { get; set; } = [];
}
