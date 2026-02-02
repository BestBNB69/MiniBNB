namespace MiniBNB.Dtos.Listing.ListingRequest
{
    public class CreateListingRequest
    {
        public required string Title { get; set; }
        public string? Description { get; set; }
        public required string City { get; set; }
        public string? PostalCode { get; set; }
        public required string Country { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxGuests { get; set; }
        public Guid HostId { get; set; }
    }
}
