

namespace MiniBNB.Models
{
    public class UserHostRoles
    {
        public Guid HostId { get; set; }
        public Users Host { get; set; } = null!;

        public Guid? CoHostId { get; set; } = null;
        public Users? CoHost { get; set; } = null;

        public Guid RoleId { get; set; }
        public Roles Role { get; set; } = null!;

        public Guid? ListingId { get; set; } = null;
        public Listings? Listing { get; set; } = null;

    }
}