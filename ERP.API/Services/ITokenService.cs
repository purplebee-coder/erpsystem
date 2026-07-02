using System.Collections.Generic;
using ERP.Persistence.Identity;

namespace ERP.API.Services
{
    public interface ITokenService
    {
        string GenerateJwtToken(ApplicationUser user, IList<string> roles);
    }
}
