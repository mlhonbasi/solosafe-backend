namespace SoloSafe.Domain.Entities
{
   public class RefreshToken : BaseEntity
   {
        public string TokenHash { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }

        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
        public bool IsRevoked => RevokedAt.HasValue;
        public bool IsUsable => !IsRevoked && !IsExpired;

        public User? User { get; set; }
   }
}
