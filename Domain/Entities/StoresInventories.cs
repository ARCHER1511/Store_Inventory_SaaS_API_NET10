namespace Domain.Entities
{
    public class StoresInventories
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string StoreId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Location { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual Stores Store { get; set; } = null!;
        public virtual ICollection<StoresInventoriesCategories> Categories { get; set; } =
            new List<StoresInventoriesCategories>();
        public virtual ICollection<StoresInventoriesProducts> Products { get; set; } =
            new List<StoresInventoriesProducts>();
        public virtual ICollection<StoresInventoriesStockMovements> StockMovements { get; set; } =
            new List<StoresInventoriesStockMovements>();
    }
}
