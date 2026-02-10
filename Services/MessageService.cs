using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using MiniBNB.Dtos.Listing.ListingRequest;
using MiniBNB.Dtos.Listing.ListingResponse;
using MiniBNB.Dtos.Message.MessageRequest;
using MiniBNB.Dtos.Message.MessageResponse;
using MiniBNB.Models;
using Models.AppDbContext;
using System.Linq;
using System.Security.Claims;




namespace MiniBNB.Services
{
    public class MessageService
    {
        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public MessageService(AppDbContext db, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
        }
        
        public string GetUserIdFromToken()
        {
            try
            {
                string? CurrentUserId = _httpContextAccessor
                            .HttpContext
                            ?.User
                            .FindFirstValue(ClaimTypes.NameIdentifier);

                if(CurrentUserId == null)
                    throw new Exception("User not authenticated");

                return CurrentUserId;
    }
            catch(Exception e)
            {
                throw e;
            }  
        
        }
        public List<GetConvsResponse> GetConversationsByLId(Guid id)
        {

            List<GetConvsResponse> conversations = _db.Conversations
                .Where(l => l.ListingId == id)
                .Select(l => new GetConvsResponse { 
                ConversationId = l.Id,
                Title = l.Title,
            }).ToList();

            string CurrentUserId = GetUserIdFromToken();

            UserHostRoles? hostUser = _db.UserHostRoles
                                        .Include(uhr => uhr.Listing)
                                        .FirstOrDefault(uhr => uhr.HostId.ToString() == CurrentUserId && uhr.ListingId == id
                                        || uhr.CoHostId.ToString() == CurrentUserId && uhr.ListingId == id);

            if (conversations == null)
                throw new Exception("conversations not found");

            if (hostUser?.CoHostId != null)
            {
                PermissionEnum[] permissionsEnum = hostUser.Permissions;
                if (permissionsEnum != null)
                {
                    bool hasupdatePermission = permissionsEnum.Contains(PermissionEnum.AccessMessages);
                    if (hasupdatePermission == false)
                    {
                        throw new Exception(CurrentUserId + " does not have permissions to Access to Messages");
                    }
                }
                else
                {
                    throw new Exception(CurrentUserId + " does not have permissions to Access to Messages");
                }
            }

            return conversations;

        }

        public List<GetMessageResponse> GetMessagesByCId(Guid id)
        {
            string CurrentUserId = GetUserIdFromToken();
            List<GetMessageResponse>? messages = _db.Messages
                .Where(l => l.ConversationId == id)
                .Select(l => new GetMessageResponse
                {
                    MessageId = l.Id,
                    CreatedAt = l.CreatedAt,
                    Content = l.Content,
                    Owner = l.User.Id == Guid.Parse(CurrentUserId) ? true : false,
                    UserInfo = new UserInfo {
                        UserId = l.User.Id,
                        UserName = l.User.Name,
                        UserEmail = l.User.EmailAddress,
                    },
                }).ToList();

            if (messages == null)
                throw new Exception("Messages not found");

            return messages;

        }

        public CreateMessageResponse CreateMessage(CreateMessageRequest request)
        {

            try
            {
                string CurrentUserId = GetUserIdFromToken();
                string userName = _db.Users.Where(l => l.Id == Guid.Parse(CurrentUserId)).Select(l => l.Name).FirstOrDefault() ?? "";
                string? listingId = _db.Conversations.Where(l => l.Id == request.ConversationId).Select(l => l.ListingId).FirstOrDefault().ToString();
                UserHostRoles? hostUser;
                if (!string.IsNullOrEmpty(listingId))
                {
                    hostUser = _db.UserHostRoles
                                            .Include(uhr => uhr.Listing)
                                            .FirstOrDefault(uhr => uhr.HostId.ToString() == CurrentUserId && uhr.ListingId == Guid.Parse(listingId)
                                            || uhr.CoHostId.ToString() == CurrentUserId && uhr.ListingId == Guid.Parse(listingId));
                } else
                {
                    hostUser = null;
                }

                Messages messages = new Messages
                {
                    Id = Guid.NewGuid(),
                    ConversationId = request.ConversationId,
                    Content = request.Content,
                    UserId = Guid.Parse(CurrentUserId)
                };

                if (hostUser?.CoHostId != null)
                {
                    PermissionEnum[] permissionsEnum = hostUser.Permissions;
                    if (permissionsEnum != null)
                    {
                        bool hasupdatePermission = permissionsEnum.Contains(PermissionEnum.RespondToMessages);
                        if (hasupdatePermission == false)
                        {
                            throw new Exception(CurrentUserId + " does not have permissions to Responds to Messages");
                        }
                    }
                    else
                    {
                        throw new Exception(CurrentUserId + " does not have permissions to Responds to Messages");
                    }
                }

                _db.Messages.Add(messages);
                _db.SaveChanges();

                return new CreateMessageResponse
                {
                    MessageId = messages.Id,
                    userName = userName,
                    Content = messages.Content,
                };
            }
            catch (Exception ex)
            {
                // log ex if you want
                throw new Exception("Error creating message");
            }

        }
        public CreateConvsResponse CreateConversation(CreateConvsRequest request)
        {
            try
            {
                Conversation convs = new Conversation
                {
                    Id = Guid.NewGuid(),
                    Title = request.Title,
                    ListingId = request.ListingId,
                };

                _db.Conversations.Add(convs);
                _db.SaveChanges();

                return new CreateConvsResponse
                {
                    ConvsId = convs.Id,
                };
            }
            catch (Exception ex)
            {
                // log ex if you want
                throw new Exception("Error creating message");
            }
        }
        
        public void DeleteConsversation(Guid id)
        {
            try
            {

                Conversation? convs = _db.Conversations.Where(l => l.Id == id).FirstOrDefault();

                // Remove listing from DB
                _db.Remove(convs);
                _db.SaveChanges();
            }
            catch
            {
                throw new Exception("Error deleting listing");
            }
        }

        public List<GetUserResponse> GetContacts()
        {
            try
            {
                Guid currentUserId = Guid.Parse(GetUserIdFromToken());

                return _db.Messages
                    .Where(m => m.UserId != currentUserId)
                    .Where(m => _db.Messages
                        .Any(myMsg => myMsg.ConversationId == m.ConversationId
                                   && myMsg.UserId == currentUserId))
                    .Select(m => m.User)
                    .Distinct()
                    .Select(u => new GetUserResponse
                    {
                        UserId = u.Id,
                        UserName = u.Name,
                        UserEmail = u.EmailAddress,
                        CreatedAt = u.CreatedAt
                    })
                    .ToList();
            }
            catch (Exception ex) 
            {
                throw new Exception("Error get contact");
            }
        }
    }
}
