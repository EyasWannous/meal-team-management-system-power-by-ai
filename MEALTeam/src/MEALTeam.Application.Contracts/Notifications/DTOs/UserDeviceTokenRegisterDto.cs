using MEALTeam.Users;

namespace MEALTeam.Notifications.DTOs;

public class UserDeviceTokenRegisterDto
{
    public string FcmToken { get; set; } = null!;
    public DeviceType DeviceType { get; set; }
    public string? Name { get; set; }
    public string DeviceId { get; set; }
}
