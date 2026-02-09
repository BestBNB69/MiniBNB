using MiniBNB.Models;

namespace MiniBNB.Dtos.Message.MessageRequest
{
    public class CreateMessageRequest
    {
        public required Guid ConversationId {  get; set; }
        public required string Content { get; set; }

    }

}
