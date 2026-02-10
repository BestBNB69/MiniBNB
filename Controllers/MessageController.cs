using Microsoft.AspNetCore.Mvc;
using MiniBNB.Service;
using MiniBNB.Dtos.Listing.ListingRequest;
using MiniBNB.Dtos.Listing.ListingResponse;
using MiniBNB.Services;
using Microsoft.AspNetCore.Authorization;
using MiniBNB.Models;
using MiniBNB.Dtos.Message.MessageRequest;
using MiniBNB.Dtos.Message.MessageResponse;

namespace MiniBNB.Controllers
{
    [ApiController]
    [Route("api/messages")]
    public class MessageController : ControllerBase
    {
        private readonly MessageService _messageService;

        public MessageController(MessageService messageService)
        {
            _messageService = messageService;
        }
        [Authorize]
        [HttpGet("convs/{id}")]
        public IActionResult GetConversations(Guid id)
        {
            List<GetConvsResponse> response = _messageService.GetConversationsByLId(id);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Conversations not found." });
            }
            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult GetMessages(Guid id)
        {
            List<GetMessageResponse> response = _messageService.GetMessagesByCId(id);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Mesaages not found." });
            }
            return Ok(response);
        }

        [Authorize]
        [HttpPost("convs")]
        public IActionResult CreateConvs(CreateConvsRequest request)
        {
            try
            {
                CreateConvsResponse response = _messageService.CreateConversation(request);
                return Ok(new { success = true, message = "Create conversation endpoint.", convsid = response.ConvsId });
            }
            catch
            {
                return StatusCode(500, new { success = false, message = "Error creating conversation." });

            }
        }

        [Authorize]
        [HttpPost]
        public IActionResult CreateMessages(CreateMessageRequest request)
        {
            try
            {
                CreateMessageResponse response = _messageService.CreateMessage(request);
                return Ok(new { success = true, message = "Creating Messages endpoint.", id = response.MessageId, name = response.userName });
            }
            catch
            {
                return StatusCode(500, new { success = false, message = "Error create messages." });
            }
        }

        [Authorize]
        [HttpDelete("convs/{id}")]
        public IActionResult DeleteListing(Guid id)
        {
            try
            {
                _messageService.DeleteConsversation(id);
                return Ok(new { success = true, message = "Delete messages endpoint." });
            }
            catch
            {
                return StatusCode(500, new { success = false, message = "Error deleting conversation." });
            }
        }

        [Authorize]
        [HttpGet("contacts")]
        public IActionResult GetContacts()
        {
            List<GetUserResponse> response = _messageService.GetContacts();
            if (response == null)
            {
                return NotFound(new { success = false, message = "Contacts not found." });
            }
            return Ok(response);
        }
    }

    }
