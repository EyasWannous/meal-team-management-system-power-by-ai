using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace MEALTeam.Users;

public class UserDeviceToken : FullAuditedEntity<Guid>
{
    public string FCMDeviceToken { get; private set; }
    public DeviceType DeviceType { get; private set; }
    public Guid? UserId { get; private set; }
    public string? Name { get; private set; }
    public string? DeviceId { get; private set; }
    public bool IsActive { get; private set; }

    private UserDeviceToken() { }

    internal UserDeviceToken(string fCMDeviceToken, DeviceType deviceType, Guid? userId = null, string? name = null, string? deviceId = null)
    {
        FCMDeviceToken = fCMDeviceToken;
        DeviceType = deviceType;
        UserId = userId;
        Name = name;
        DeviceId = deviceId;
        IsActive = true;
    }

    public void SetIsActive(bool isActive)
    {
        IsActive = isActive;
    }

    public void SetUserId(Guid? userId)
    {
        UserId = userId;
    }

    public void SetDeviceId(string? deviceId)
    {
        DeviceId = deviceId;
    }

    public void SetName(string? name)
    {
        Name = name;
    }

    public void SetFCMDeviceToken(string fCMDeviceToken)
    {
        FCMDeviceToken = fCMDeviceToken;
    }
}
