using System;

namespace MiniBNB.Models
{

    public class RefreshJWT
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public Users User { get; set; } = null!;

        public string TokenHash { get; set; } = null!;

        public DateTime ExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? RevokedAt { get; set; }
    }
}