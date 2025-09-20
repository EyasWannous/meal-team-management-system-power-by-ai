using MEALTeam.Notifications.DTOs;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MEALTeam.Notifications;

public interface IUserDeviceTokenAppService : IApplicationService
{
    Task RegisterAsync(UserDeviceTokenRegisterDto registerDto);
    Task RemoveDeviceTokenAsync([Required] string deviceToken);
}