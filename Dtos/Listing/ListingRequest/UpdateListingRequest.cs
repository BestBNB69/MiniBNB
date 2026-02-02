namespace MiniBNB.Dtos.Listing.ListingRequest
{
    public class UpdateListingRequest
    {
        public Guid ListingId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public decimal? PricePerNight { get; set; }
        public int? MaxGuests { get; set; }
    }
}
