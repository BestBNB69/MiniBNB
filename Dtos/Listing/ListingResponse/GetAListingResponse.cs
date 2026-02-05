using Microsoft.IdentityModel.Tokens;
using MiniBNB.Models;

namespace MiniBNB.Dtos.Listing.ListingResponse
{
    public class GetAListingResponse
    {
        public Guid Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public required string City { get; set; }
        public required string Address { get; set; }
        public string? PostalCode { get; set; }
        public required string Country { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxGuests { get; set; }
        public int Price { get; set; }
        public int Surface { get; set; }
        public bool Available { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<Locations>? Location { get; set; } = null;
        public List<Equipments>? Equipment { get; set; } = null;
        public required List<ListingImages> Photos { get; set; }
        public required List<String> hostnames { get; set; }
    }
}

 