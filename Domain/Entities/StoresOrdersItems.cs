namespace Domain.Entities
{
    public class StoresOrdersItems
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string OrderId { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal LineTotal { get; set; }
        public virtual StoresOrders Order { get; set; } = null!;
        public virtual StoresInventoriesProducts Product { get; set; } = null!;
    }
}
