namespace MiniBNB.Dtos.Listing.ListingRequest
{
    public class CreateListingRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxGuests { get; set; }
        public Guid HostId { get; set; }
    }
}
