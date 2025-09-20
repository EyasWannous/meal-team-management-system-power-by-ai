using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.PermissionManagement;

namespace MEALTeam.Data;

public class RolesDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IIdentityRoleRepository _roleRepository;
    private readonly IdentityRoleManager _roleManager;
    private readonly IGuidGenerator _guidGenerator;
    private readonly ICurrentTenant _currentTenant;
    private readonly IPermissionManager _permissionManager;
    private readonly IdentityUserManager _userManager;
    private readonly IPermissionDataSeeder _permissionDataSeeder;
    private readonly IPermissionDefinitionManager _permissionDefinitionManager;

    public RolesDataSeedContributor(
        IIdentityRoleRepository roleRepository,
        IdentityRoleManager roleManager,
        IGuidGenerator guidGenerator,
        ICurrentTenant currentTenant,
        IPermissionManager permissionManager,
        IdentityUserManager userManager,
        IPermissionDataSeeder permissionDataSeeder,
        IPermissionDefinitionManager permissionDefinitionManager)
    {
        _roleRepository = roleRepository;
        _roleManager = roleManager;
        _guidGenerator = guidGenerator;
        _currentTenant = currentTenant;
        _permissionManager = permissionManager;
        _userManager = userManager;
        _permissionDataSeeder = permissionDataSeeder;
        _permissionDefinitionManager = permissionDefinitionManager;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        var adminUser = await _userManager.FindByNameAsync("admin");
        if (adminUser is not null)
        {
            // get ALL permissions
            var allPermissions = (await _permissionDefinitionManager
                .GetPermissionsAsync())
                .Select(p => p.Name)
                .ToList();

            // seed all to Admin role
            await _permissionDataSeeder.SeedAsync(
                RolePermissionValueProvider.ProviderName,
                "admin",
                allPermissions,
                context?.TenantId
            );
        }

        Guid? tenantId = context?.TenantId;

        using (_currentTenant.Change(tenantId))
        {
            var existingRoles = await _roleRepository.GetListAsync();

            if (!existingRoles.Any(r => r.Name == "MEAL Manager"))
            {
                var mEALManagerRole = new IdentityRole(_guidGenerator.Create(), "MEAL Manager", tenantId)
                {
                    IsDefault = false,
                    IsPublic = true
                };
                await _roleManager.CreateAsync(mEALManagerRole);

                //await _permissionManager.SetForRoleAsync("admin", "Test.Content.Create", true);
            }

            if (!existingRoles.Any(r => r.Name == "Charity Manager"))
            {
                var charityManagerRole = new IdentityRole(_guidGenerator.Create(), "Charity Manager", tenantId)
                {
                    IsDefault = false,
                    IsPublic = true
                };
                await _roleManager.CreateAsync(charityManagerRole);
            }

            if (!existingRoles.Any(r => r.Name == "Monitoring Member"))
            {
                var monitoringMemberRole = new IdentityRole(_guidGenerator.Create(), "Monitoring Member", tenantId)
                {
                    IsDefault = false,
                    IsPublic = true
                };
                await _roleManager.CreateAsync(monitoringMemberRole);
            }

            if (!existingRoles.Any(r => r.Name == "Project Manager"))
            {
                var projectManagerRole = new IdentityRole(_guidGenerator.Create(), "Project Manager", tenantId)
                {
                    IsDefault = false,
                    IsPublic = true
                };
                await _roleManager.CreateAsync(projectManagerRole);
            }
        }

        var user = new IdentityUser(_guidGenerator.Create(), "moeyad", "moeyad@gmail.com");
        await _userManager.CreateAsync(user, "1q2w3E*");
        await _userManager.AddToRoleAsync(user, "Monitoring Member");

        var user2 = new IdentityUser(_guidGenerator.Create(), "charity", "charity@gmail.com");
        await _userManager.CreateAsync(user2, "1q2w3E*");
        await _userManager.AddToRoleAsync(user2, "Charity Manager");

        var user3 = new IdentityUser(_guidGenerator.Create(), "project", "project@gmail.com");
        await _userManager.CreateAsync(user3, "1q2w3E*");
        await _userManager.AddToRoleAsync(user3, "Project Manager");

        var user4 = new IdentityUser(_guidGenerator.Create(), "meal", "meal@gmail.com");
        await _userManager.CreateAsync(user4, "1q2w3E*");
        await _userManager.AddToRoleAsync(user4, "MEAL Manager");
    }
}
