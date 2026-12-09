namespace Domain.Entities
{
    public class StoresPayments
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string OrderId { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? TransactionReference { get; set; } = string.Empty;
        public DateTime? PaidAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual StoresOrders Order { get; set; } = null!;
        public virtual ICollection<StoresTransactions> Transactions { get; set; } =
            new List<StoresTransactions>();
    }
}
