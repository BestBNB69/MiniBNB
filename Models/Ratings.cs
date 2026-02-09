namespace MiniBNB.Models
{
    public class Ratings
    {
        public Guid Id { get; set; }
        public int Score { get; set; }
        public Guid UserId { get; set; }
        public Users User { get; set; } = null!;
        public Guid ListingId { get; set; }
        public Listings Listing { get; set; } = null!;
    }
}
