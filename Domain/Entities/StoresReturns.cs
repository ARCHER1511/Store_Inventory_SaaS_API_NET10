namespace Domain.Entities
{
    public class StoresReturns
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string OrderId { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal RefundAmount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = "Requested";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedAt { get; set; }
        public virtual StoresOrders Order { get; set; } = null!;
        public virtual StoresInventoriesProducts Product { get; set; } = null!;
    }
}
