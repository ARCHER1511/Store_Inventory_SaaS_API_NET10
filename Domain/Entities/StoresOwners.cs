namespace Domain.Entities
{
    public class StoresOwners
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? StoreId { get; set; } = string.Empty;
        public string? UserId { get; set; } = string.Empty;
        public bool IsPrimaryOwner { get; set; }
        public decimal OwnershipPercentage { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public virtual Stores Store { get; set; } = null!;
        public virtual AppUser User { get; set; } = null!;
    }
}
