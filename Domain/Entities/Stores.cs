namespace Domain.Entities
{
    public class Stores
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? ContactEmail { get; set; } = string.Empty;
        public string? ContactPhone { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public virtual ICollection<StoresOwners> Owners { get; set; } = new List<StoresOwners>();
        public virtual ICollection<StoresSellers> Sellers { get; set; } = new List<StoresSellers>();
        public virtual ICollection<StoresCustomers> Customers { get; set; } =
            new List<StoresCustomers>();
        public virtual ICollection<StoresSuppliers> Suppliers { get; set; } =
            new List<StoresSuppliers>();
        public virtual ICollection<StoresInventories> Inventories { get; set; } =
            new List<StoresInventories>();
        public virtual ICollection<StoresDiscountsPromotions> DiscountsPromotions { get; set; } =
            new List<StoresDiscountsPromotions>();
        public virtual ICollection<StoresOrders> Orders { get; set; } = new List<StoresOrders>();
        public virtual ICollection<StoresTransactions> Transactions { get; set; } =
            new List<StoresTransactions>();
        public virtual ICollection<StoresAuditLog> AuditLogs { get; set; } =
            new List<StoresAuditLog>();
    }
}
