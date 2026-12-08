namespace Domain.Entities
{
    public class StoresAuditLog
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? StoreId { get; set; } = string.Empty;
        public string? UserId { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? Oldvalues { get; set; } = string.Empty;
        public string? NewValues { get; set; } = string.Empty;
        public string? IpAddress { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual Stores Store { get; set; } = null!;
        public virtual AppUser User { get; set; } = null!;
    }
}
