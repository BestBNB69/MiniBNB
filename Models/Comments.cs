namespace MiniBNB.Models
{
    public class Comments
    {
        public Guid Id { get; set; }
        public Guid ListingId { get; set; }
        public Listings? Listing { get; set; } = null;
        public Guid UserId { get; set; }
        public Users? User { get; set; } = null;
        public  Guid? ParentCommentId { get; set; }
        public Comments? ParentComment { get; set; }
        public ICollection<Comments>? Replies { get; set; }
        public required string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
