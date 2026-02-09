using Microsoft.IdentityModel.Tokens;
using MiniBNB.Models;

namespace MiniBNB.Dtos.Listing.ListingResponse
{
    public class GetListingResponse
    {
        public Guid Id { get; set; }
        public required HostInfo HostInfo { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public required string City { get; set; }
        public required string Address { get; set; }
        public string? PostalCode { get; set; }
        public required string Country { get; set; }
        public decimal PricePerNight { get; set; }
        public int? MaxGuests { get; set; }
        public decimal Price { get; set; }
        public int Surface { get; set; }
        public bool Available { get; set; }
        public List<Locations>? Location { get; set; } = null;
        public List<Equipments>? Equipment { get; set; } = null;
        public required List<ListingImageResponse> Photos { get; set; }
        public double AverageRating { get; set; } = 0;
        public int TotalReviews { get; set; } = 0;
    }

    public class HostInfo
    {
        public Guid HostId { get; set; }
        public required string HostName { get; set; }
        public required string HostEmail { get; set; }
        public DateTime? joinedYear { get; set; }
    }
    public class ListingImageResponse
    {
        public Guid Id { get; set; }
        public required string ImageUrl { get; set; }
        public bool IsCover { get; set; }
        public int Order { get; set; }
    }
}

 