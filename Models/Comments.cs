namespace MiniBNB.Models
{
    public class Comments
    {
        public Guid Id { get; set; }
        public required Guid ListingId { get; set; }
        public required Listings Listing { get; set; }
        public required Guid UserId { get; set; }
        public required Users User { get; set; }
        public  Guid? ParentCommentId { get; set; }
        public Comments? ParentComment { get; set; }
        public ICollection<Comments>? Replies { get; set; }
        public required string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
