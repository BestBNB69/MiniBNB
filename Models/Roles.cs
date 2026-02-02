using System.Collections.Generic;

namespace MiniBNB.Models
{
    public class Roles
    {
        public Guid Id { get; set; }

        public RolesEnum Role { get; set; } = RolesEnum.User;
        public PermissionEnum? Permission { get; set; } = null;

        // Navigation
        public ICollection<UserHostRoles> UserRoles { get; set; } = new List<UserHostRoles>();
    }

    public enum RolesEnum
    {
        User,
        Host,
        Admin,
    }

    public enum PermissionEnum
    {
        RespondToMessages,
        AccessMessages,
        UpdateListings,
    }
}