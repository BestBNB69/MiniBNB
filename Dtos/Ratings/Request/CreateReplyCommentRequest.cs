namespace MiniBNB.Dtos.Ratings.Request
{
    public class CreateReplyCommentRequest
    {
        public Guid ListingId { get; set; }
        public Guid ParentCommentId { get; set; }

        public string Content { get; set; } = null!;
    }

}
