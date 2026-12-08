namespace Domain.Entities
{
    public class StoresUsersProfiles
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? UserId { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; } = string.Empty;
        public string? AddressLine1 { get; set; } = string.Empty;
        public string? City { get; set; } = string.Empty;
        public string? Country { get; set; } = string.Empty;
        public DateOnly? DateOfBirth { get; set; }
        public string? PrefferedLanguage { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public virtual AppUser? User { get; set; } = null!;

    }
}
