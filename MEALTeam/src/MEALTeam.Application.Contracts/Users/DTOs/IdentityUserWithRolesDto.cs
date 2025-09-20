using System.Collections.Generic;
using Volo.Abp.Identity;

namespace MEALTeam.Users.DTOs;

public class IdentityUserWithRolesDto : IdentityUserDto
{
    public ICollection<string> Roles { get; set; }
}
