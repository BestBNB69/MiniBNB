using MiniBNB.Models;

namespace MiniBNB.Dtos.Listing.ListingResponse
{
    public class AssignCoHostResponse
    {
        public Guid ListingId { get; set; }
        public Guid CoHostUserId { get; set; }
        public PermissionEnum[] Permissions { get; set; } = [];
    }
}
