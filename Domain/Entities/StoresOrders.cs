namespace Domain.Entities
{
    public class StoresOrders
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string StoreId { get; set; } = string.Empty;
        public string CustomerId { get; set; } = string.Empty;
        public string? SellerId { get; set; } = string.Empty;
        public string? DiscountPromotionId { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Notes { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public virtual Stores Store { get; set; } = null!;
        public virtual StoresCustomers Customer { get; set; } = null!;
        public virtual StoresSellers? Seller { get; set; }
        public virtual StoresDiscountsPromotions? DiscountPromotion { get; set; }
        public virtual ICollection<StoresOrdersItems> Items { get; set; } =
            new List<StoresOrdersItems>();
        public virtual ICollection<StoresPayments> Payments { get; set; } =
            new List<StoresPayments>();
        public virtual ICollection<StoresReturns> Returns { get; set; } = new List<StoresReturns>();
        public virtual ICollection<StoresTransactions> Transactions { get; set; } =
            new List<StoresTransactions>();
    }
}
