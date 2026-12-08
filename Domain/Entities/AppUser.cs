using Microsoft.AspNetCore.Identity;

namespace Domain.Entities
{
    public class AppUser : IdentityUser<string>
    {
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public virtual StoresUsersProfiles? Profile { get; set; }
        public virtual ICollection<StoresOwners> OwnedStores { get; set; } =
            new List<StoresOwners>();
        public virtual ICollection<StoresSellers> SellerRoles { get; set; } =
            new List<StoresSellers>();
        public virtual ICollection<StoresCustomers> CustomerProfiles { get; set; } =
            new List<StoresCustomers>();
        public virtual ICollection<StoresAuditLog> AuditLogs { get; set; } =
            new List<StoresAuditLog>();
    }
}
