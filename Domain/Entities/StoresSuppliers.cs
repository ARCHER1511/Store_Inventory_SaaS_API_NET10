namespace Domain.Entities
{
    public class StoresSuppliers
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string StoreId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? ContactPerson { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? Phone { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual Stores Store { get; set; } = null!;
        public virtual ICollection<StoresInventoriesStockMovements> StockMovements { get; set; } = new List<StoresInventoriesStockMovements>();
    }
}
