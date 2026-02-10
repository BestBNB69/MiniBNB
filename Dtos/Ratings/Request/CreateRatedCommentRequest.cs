namespace MiniBNB.Dtos.Ratings.Request
{
    public class CreateRatedCommentRequest
    {
        public Guid ListingId { get; set; }

        public string Content { get; set; } = null!;

        public int Score { get; set; } // 1-5, required
    }

}
