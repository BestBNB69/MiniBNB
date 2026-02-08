namespace MiniBNB.Dtos.Listing.ListingResponse
{
    public class FilterListingsResponse
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public List<GetListingResponse> Listings { get; set; } = new List<GetListingResponse>();
    }
}
