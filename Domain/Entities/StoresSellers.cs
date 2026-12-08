namespace Domain.Entities
{
    public class StoresSellers
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? StoreId { get; set; } = string.Empty;
        public string? UserId { get; set; } = string.Empty;
        public string? JobTitle { get; set; } = string.Empty;
        public decimal? CommissionRate { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime HiredAt { get; set; } = DateTime.UtcNow;
        public virtual Stores Store { get; set; } = null!;
        public virtual AppUser User { get; set; } = null!;
    }
}
