using MiniBNB.Models;

namespace MiniBNB.Dtos.Listing.ListingRequest
{
    public class FilterListingsRequest
    {
        public string? City { get; set; }
        public string? Country { get; set; }
        public decimal? PriceMin { get; set; }
        public decimal? PriceMax { get; set; }
        public int? MaxGuests { get; set; }
        public bool? Available { get; set; }
        public List<Locations>? LocationTags { get; set; } = null;
        public List<Equipments>? EquipmentTags { get; set; } = null;
        public int? SurfaceMin { get; set; }
        public int? SurfaceMax { get; set; }

        // Sorting
        public ListingSortBy SortBy { get; set; } = ListingSortBy.Price;
        public SortOrder SortOrder { get; set; } = SortOrder.Ascending;

        // Pagination
        public int Page { get; set; } = 1; // 1-based
        public int PageSize { get; set; } = 10;
    }

    public enum ListingSortBy
    {
        Price,
        Surface,
        MaxGuests,
        CreatedAt
    }

    public enum SortOrder
    {
        Ascending,
        Descending
    }
}
