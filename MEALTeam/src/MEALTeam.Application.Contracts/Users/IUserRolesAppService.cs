using MEALTeam.Users.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MEALTeam.Users;

public interface IUserRolesAppService
{
    Task<List<IdentityUserWithRolesDto>> GetListWithRolesAsync();
}
