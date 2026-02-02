using System.Collections.Generic;

namespace MiniBNB.Models
{
    public class Roles
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        // Navigation
        public ICollection<UserRoles> UserRoles { get; set; } = new List<UserRoles>();
    }
}