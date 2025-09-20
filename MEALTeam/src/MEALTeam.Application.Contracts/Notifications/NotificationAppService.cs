using MEALTeam.Notifications.DTOs;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace MEALTeam.Notifications;

public interface INotificationAppService
{
    Task<PagedResultDto<NotificationOutboxDto>> GetListAsync(PagedResultRequestDto input);
}
