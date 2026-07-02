using Microsoft.AspNetCore.Identity;

namespace ERP.Persistence.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public int? BranchId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
