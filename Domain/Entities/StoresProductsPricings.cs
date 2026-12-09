namespace Domain.Entities
{
    public class StoresProductsPricings
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ProductId { get; set; } = string.Empty;
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal? CompareAtPrice { get; set; }
        public string Currency { get; set; } = "USD";
        public DateTime EffectiveForm { get; set; } = DateTime.UtcNow;
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; } = true;
        public virtual StoresInventoriesProducts Product { get; set; } = null!;
    }
}
