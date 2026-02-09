namespace MiniBNB.Dtos.Message.MessageResponse
{
    public class GetConvsResponse
    {
        public Guid ConversationId { get; set; }
        public required string Title { get; set; } = string.Empty;
    }
}
