using MEALTeam.Users.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;

namespace MEALTeam.Users;

public class UserRolesAppService : MEALTeamAppService, IUserRolesAppService
{
    protected IdentityUserManager UserManager { get; }
    protected IIdentityUserRepository UserRepository { get; }
    protected IIdentityRoleRepository RoleRepository { get; }
    protected IOptions<IdentityOptions> IdentityOptions { get; }
    protected IPermissionChecker PermissionChecker { get; }

    public UserRolesAppService(
        IdentityUserManager userManager,
        IIdentityUserRepository userRepository,
        IIdentityRoleRepository roleRepository,
        IOptions<IdentityOptions> identityOptions,
        IPermissionChecker permissionChecker)
    {
        UserManager = userManager;
        UserRepository = userRepository;
        RoleRepository = roleRepository;
        IdentityOptions = identityOptions;
        PermissionChecker = permissionChecker;
    }


    public async Task<List<IdentityUserWithRolesDto>> GetListWithRolesAsync()
    {
        // 1. Get all users from the repository.
        var users = await UserRepository.GetListAsync();
        var userWithRolesDtos = new List<IdentityUserWithRolesDto>();

        // 2. Iterate over each user.
        foreach (var user in users)
        {
            // 3. Get the roles for the current user.
            var roles = await UserManager.GetRolesAsync(user);

            // 4. Manually map the IdentityUser and roles to our custom DTO.
            //    You can also use ABP's IObjectMapper for more complex scenarios.
            var userWithRolesDto = new IdentityUserWithRolesDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Name = user.Name,
                Surname = user.Surname,
                IsActive = user.IsActive,
                AccessFailedCount = user.AccessFailedCount,
                ConcurrencyStamp = user.ConcurrencyStamp,
                CreationTime = user.CreationTime,
                CreatorId = user.CreatorId,
                DeleterId = user.DeleterId,
                DeletionTime = user.DeletionTime,
                EmailConfirmed = user.EmailConfirmed,
                EntityVersion = user.EntityVersion,
                IsDeleted = user.IsDeleted,
                LastModificationTime = user.LastModificationTime,
                LastModifierId = user.LastModifierId,
                LastPasswordChangeTime = user.LastPasswordChangeTime,
                LockoutEnabled = user.LockoutEnabled,
                LockoutEnd = user.LockoutEnd,
                PhoneNumber = user.PhoneNumber,
                PhoneNumberConfirmed = user.PhoneNumberConfirmed,
                TenantId = user.TenantId,
                Roles = [.. roles] // Assign the list of role names.
            };

            userWithRolesDtos.Add(userWithRolesDto);
        }

        // 5. Return the final list.
        return userWithRolesDtos;
    }
}
