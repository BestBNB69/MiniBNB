using MiniBNB.Models;

namespace MiniBNB.Dtos.Listing.ListingRequest
{
    public class UpdateListingRequest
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

        public List<UpdateImageRequest> Images { get; set; } = new List<UpdateImageRequest>();

    }

    public class UpdateImageRequest
    {
        public Guid? Id { get; set; }       // null = new image
        public bool IsCover { get; set; }
        public int Order { get; set; }
        public byte[]? ImageData { get; set; } // only for new images
    }
}
