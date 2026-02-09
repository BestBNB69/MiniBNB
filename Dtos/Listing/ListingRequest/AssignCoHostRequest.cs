using MiniBNB.Models;

namespace MiniBNB.Dtos.Listing.ListingRequest
{
    public class AssignCoHostRequest
    {
        public Guid ListingId { get; set; }
        public Guid CoHostUserId { get; set; }
        public PermissionEnum[] Permissions { get; set; } = [];
    }

}
