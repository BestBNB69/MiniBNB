namespace MiniBNB.Dtos.Ratings.Response
{
    public class GetLisitngCommentsResponse
    {
        public Guid Id { get; set; }

        public string? Name { get; set; } = "";

        public string Content { get; set; } = null!;

        public int? Score { get; set; }

        public Guid? ParentCommentId { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<GetLisitngCommentsResponse> Replies { get; set; } = new();
    }
}

