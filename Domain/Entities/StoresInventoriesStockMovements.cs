namespace Domain.Entities
{
    public class StoresInventoriesStockMovements
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string InventoryId { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public string? SupplierId { get; set; } = string.Empty;
        public string? PreformedByUserId { get; set; } = string.Empty;
        public string MovementType { get; set; } = string.Empty;
        public int QuantiyChange { get; set; }
        public string? ReferenceNumber { get; set; } = string.Empty;
        public string? Notes { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual StoresInventories Inventory { get; set; } = null!;
        public virtual StoresInventoriesProducts Product { get; set; } = null!;
        public virtual StoresSuppliers? Supplier { get; set; }
        public virtual AppUser? PerformedByUser { get; set; }
    }
}
