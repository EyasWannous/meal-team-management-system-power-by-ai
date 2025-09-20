using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace MEALTeam.Users;

public class UserDeviceTokenManager : DomainService
{
    private const int InactiveDeviceRetentionMonths = 2;
    private readonly IRepository<UserDeviceToken, Guid> _userDeviceTokenRepository;

    public UserDeviceTokenManager(IRepository<UserDeviceToken, Guid> userDeviceTokenRepository)
    {
        _userDeviceTokenRepository = userDeviceTokenRepository;
    }

    public async Task RegisterDeviceAsync(string fcmToken, DeviceType deviceType, string deviceId, Guid? userId = null, string? name = null)
    {
        var existingDevice =
            await _userDeviceTokenRepository.FirstOrDefaultAsync(d => d.DeviceId == deviceId);

        if (existingDevice == null)
        {
            var newDevice = new UserDeviceToken(fcmToken, deviceType, userId, name, deviceId);
            await _userDeviceTokenRepository.InsertAsync(newDevice);
            return;
        }

        var isFcmTokenExist = await _userDeviceTokenRepository.AnyAsync(x => x.FCMDeviceToken == fcmToken);
        if (existingDevice.FCMDeviceToken != fcmToken && isFcmTokenExist)
        {
            throw new BusinessException(); //TODO
        }

        existingDevice.SetUserId(userId);
        existingDevice.SetName(name);
        existingDevice.SetFCMDeviceToken(fcmToken);
        existingDevice.SetDeviceId(deviceId);

        await _userDeviceTokenRepository.UpdateAsync(existingDevice);
    }

    public async Task DeactivateDeviceAsync(Guid deviceId)
    {
        var device = await _userDeviceTokenRepository.GetAsync(deviceId);

        device.SetIsActive(false);

        await _userDeviceTokenRepository.UpdateAsync(device);
    }

    public async Task DeactivateDeviceAsync(string token)
    {
        var device = await _userDeviceTokenRepository.GetAsync(x => x.FCMDeviceToken == token);

        device.SetIsActive(false);

        await _userDeviceTokenRepository.UpdateAsync(device);
    }

    public async Task<List<UserDeviceToken>> GetUserDevicesAsync(Guid userId)
    {
        return await _userDeviceTokenRepository.GetListAsync(d => d.UserId == userId && d.IsActive);
    }

    public async Task CleanupInactiveDevicesAsync()
    {
        await _userDeviceTokenRepository.DeleteAsync(d =>
            !d.IsActive &&
            d.LastModificationTime < Clock.Now.AddMonths(InactiveDeviceRetentionMonths));
    }
}