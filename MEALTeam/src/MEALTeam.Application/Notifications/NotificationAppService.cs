using MEALTeam.Notifications.DTOs;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace MEALTeam.Notifications;

public class NotificationAppService : MEALTeamAppService, INotificationAppService
{
    private readonly IRepository<UserNotificationOutbox, Guid> _userNotificationRepository;
    private readonly IRepository<NotificationOutbox, Guid> _notificationRepository;

    public NotificationAppService(
        IRepository<UserNotificationOutbox, Guid> UuerNotificationRepository,
        IRepository<NotificationOutbox, Guid> notificationRepository)
    {
        _userNotificationRepository = UuerNotificationRepository;
        _notificationRepository = notificationRepository;
    }

    [Authorize(Roles = "admin,MEAL Manager")]
    public async Task<PagedResultDto<NotificationOutboxDto>> GetListAsync(PagedResultRequestDto input)
    {
        var query = await _userNotificationRepository.GetQueryableAsync();

        var notificationIdQuery = query
            .Where(x => x.UserId == CurrentUser.Id)
            .OrderByDescending(x => x.CreationTime)
            .Select(x => x.NotificationOutboxId);

        var totalCount = await AsyncExecuter.CountAsync(notificationIdQuery);

        notificationIdQuery = notificationIdQuery.PageBy(input);

        var notificationIds = await AsyncExecuter.ToListAsync(notificationIdQuery);

        var notificationsQuery = await _notificationRepository.GetQueryableAsync();
        notificationsQuery = notificationsQuery
            .Where(x => notificationIds.Contains(x.Id))
            .OrderByDescending(x => x.CreationTime);

        var notifications = await AsyncExecuter.ToListAsync(notificationsQuery);

        var notificationDtos = ObjectMapper.Map<List<NotificationOutbox>, List<NotificationOutboxDto>>(notifications);

        return new PagedResultDto<NotificationOutboxDto>(totalCount, notificationDtos);
    }
}
