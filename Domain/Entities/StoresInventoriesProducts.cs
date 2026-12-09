namespace Domain.Entities
{
    public class StoresInventoriesProducts
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string InventoryId { get; set; } = string.Empty;
        public string CategoryId { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int QuantityOnHand { get; set; }
        public int ReorderLevel { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public virtual StoresInventories Inventory { get; set; } = null!;
        public virtual StoresInventoriesCategories Category { get; set; } = null!;
        public virtual ICollection<StoresProductsPricings> Pricings { get; set; } =
            new List<StoresProductsPricings>();
        public virtual ICollection<StoresInventoriesStockMovements> StockMovements { get; set; } =
            new List<StoresInventoriesStockMovements>();
        public virtual ICollection<StoresOrdersItems> OrderItems { get; set; } =
            new List<StoresOrdersItems>();
        public virtual ICollection<StoresReturns> Returns { get; set; } = new List<StoresReturns>();
    }
}
