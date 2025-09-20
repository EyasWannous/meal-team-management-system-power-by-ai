using System.Collections.Generic;

namespace MEALTeam.Notifications.DTOs;

public class NotificationResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
    public string ResponseId { get; set; }
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public List<string> FailedTokens { get; set; } = [];
}
