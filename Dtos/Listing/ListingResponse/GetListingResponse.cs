using Microsoft.IdentityModel.Tokens;
using MiniBNB.Models;

namespace MiniBNB.Dtos.Listing.ListingResponse
{
    public class GetListingResponse
    {
        public required HostInfo HostInfo { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required string Address { get; set; }
        public decimal PricePerNight { get; set; }
        public int Size { get; set; }
        public required List<ListingImages> Photos { get; set; }
    }

    public class HostInfo
    {
        public Guid HostId { get; set; }
        public required string HostName { get; set; }
        public required string HostEmail { get; set; }
    }
}

 