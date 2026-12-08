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
        public DbSet<Stores> Stores => Set<Stores>();
        public DbSet<StoresAuditLog> StoresAuditLogs => Set<StoresAuditLog>();
        public DbSet<StoresCustomers> StoresCustomers => Set<StoresCustomers>();
        public DbSet<StoresDiscountsPromotions> StoresDiscountsPromotions => Set<StoresDiscountsPromotions>();
        public DbSet<StoresInventories> StoresInventories => Set<StoresInventories>();
        public DbSet<StoresInventoriesCategories> StoresInventoriesCategories => Set<StoresInventoriesCategories>();
        public DbSet<StoresInventoriesProducts> StoresInventoriesProducts => Set<StoresInventoriesProducts>();
        public DbSet<StoresInventoriesStockMovements> StoresInventoriesStockMovements => Set<StoresInventoriesStockMovements>();
        public DbSet<StoresOrders> StoresOrders => Set<StoresOrders>();
        public DbSet<StoresOrdersItems> StoresOrdersItems => Set<StoresOrdersItems>();
        public DbSet<StoresOwners> StoresOwners => Set<StoresOwners>();
        public DbSet<StoresPayments> StoresPayments => Set<StoresPayments>();
        public DbSet<StoresProductsPricings> StoresProductsPricings => Set<StoresProductsPricings>();
        public DbSet<StoresReturns> StoresReturns => Set<StoresReturns>();
        public DbSet<StoresSellers> StoresSellers => Set<StoresSellers>();
        public DbSet<StoresSuppliers> StoresSuppliers => Set<StoresSuppliers>();
        public DbSet<StoresTransactions> StoresTransactions => Set<StoresTransactions>();
        public DbSet<StoresUsersProfiles> StoresUsersProfiles => Set<StoresUsersProfiles>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
           base.OnModelCreating(builder);
           builder.ApplyConfigurationsFromAssembly(typeof(StoreInventoryDbContext).Assembly);
        }
    }
}
