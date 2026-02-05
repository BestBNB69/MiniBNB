using MiniBNB.Models;

namespace MiniBNB.Dtos.Listing.ListingRequest
{
    public class CreateListingRequest
    {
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
        public List<Locations>? Location { get; set; } = null;
        public List<Equipments>? Amenities { get; set; } = null;
        public List<CreateImageRequest> createImages { get; set; } = new List<CreateImageRequest>();

    }

    public class CreateImageRequest
    {
        public string ImageUrl { get; set; } = null!;
        public bool IsCover { get; set; }
        public int Order { get; set; }
        public Byte[] ImageData { get; set; } = null!;
    }
}
