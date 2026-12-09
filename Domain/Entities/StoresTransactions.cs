namespace Domain.Entities
{
    public class StoresTransactions
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string StoreId { get; set; } = string.Empty;
        public string? OrderId { get; set; } = string.Empty;
        public string? PaymentId { get; set; } = string.Empty;
        public string TransactionType { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual Stores Store { get; set; } = null!;
        public virtual StoresOrders? Order { get; set; }
        public virtual StoresPayments? Payment { get; set; }
    }
}
