using MEALTeam.Notifications.DTOs;
using MEALTeam.Users;
using Microsoft.AspNetCore.Authorization;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace MEALTeam.Notifications;

public class UserDeviceTokenAppService : MEALTeamAppService, IUserDeviceTokenAppService
{
    private readonly UserDeviceTokenManager _userDeviceTokenManager;
    private readonly IRepository<UserDeviceToken, Guid> _userDeviceTokenManagerRepository;
    public UserDeviceTokenAppService(
        UserDeviceTokenManager userDeviceTokenManager,
        IRepository<UserDeviceToken, Guid> userDeviceTokenManagerRepository)
    {
        _userDeviceTokenManager = userDeviceTokenManager;
        _userDeviceTokenManagerRepository = userDeviceTokenManagerRepository;
    }

    [Authorize]
    public async Task RegisterAsync(UserDeviceTokenRegisterDto registerDto)
    {
        await _userDeviceTokenManager.RegisterDeviceAsync(
            registerDto.FcmToken,
            registerDto.DeviceType,
            registerDto.DeviceId,
            CurrentUser.GetId(),
            registerDto.Name
        );
    }

    [Authorize] //TODO
    public async Task RemoveDeviceTokenAsync([Required] string deviceToken)
    {
        Guid userId = CurrentUser.Id!.Value;

        var fcmDevice = await _userDeviceTokenManagerRepository
            .FindAsync(a => a.UserId == userId && a.FCMDeviceToken == deviceToken);

        if (fcmDevice is null)
            throw new BusinessException(); //TODO

        await _userDeviceTokenManagerRepository.DeleteAsync(fcmDevice);
    }

}