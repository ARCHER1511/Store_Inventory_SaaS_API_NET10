namespace Domain.Entities
{
    public class StoresCustomers
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string StoreId { get; set; } = string.Empty;
        public string? UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? Phone { get; set; } = string.Empty;
        public string? ShippingAddress { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual Stores Store { get; set; } = null!;
        public virtual AppUser? User { get; set; } = null!;
        public virtual ICollection<StoresOrders> Orders { get; set; } = new List<StoresOrders>();
    }
}
