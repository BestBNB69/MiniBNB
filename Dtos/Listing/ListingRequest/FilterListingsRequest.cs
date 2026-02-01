namespace MiniBNB.Dtos.Listing.ListingRequest
{
    public class FilterListingsRequest
    {
        public decimal? MinPricePerNight { get; set; }
        public decimal? MaxPricePerNight { get; set; }
        public int? MinGuests { get; set; }
        public int? MaxGuests { get; set; }
        public string? Location { get; set; }
    }
}
