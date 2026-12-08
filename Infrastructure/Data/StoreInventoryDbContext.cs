using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities;

namespace Infrastructure.Data
{
    public class StoreInventoryDbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public StoreInventoryDbContext(DbContextOptions<StoreInventoryDbContext> options) : base(options)
        {

        }

    }
}
