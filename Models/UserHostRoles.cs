

namespace MiniBNB.Models
{
    public class UserHostRoles
    {
        public Guid Id { get; set; }
        public Guid HostId { get; set; }
        public Users Host { get; set; } = null!;

        public Guid? CoHostId { get; set; } = null;
        public Users? CoHost { get; set; } = null;
        public Guid? ListingId { get; set; } = null;
        public Listings? Listing { get; set; } = null;

        public RolesEnum Role { get; set; } = RolesEnum.User;
        public PermissionEnum[]? Permissions { get; set; } = null;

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
