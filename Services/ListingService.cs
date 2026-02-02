using MiniBNB.Dtos.Listing.ListingRequest;
using MiniBNB.Dtos.Listing.ListingResponse;
using Models.AppDbContext;
using MiniBNB.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;


namespace MiniBNB.Services
{
    public class ListingService
    {
        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ListingService(AppDbContext db, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
        }

        private string? CurrentUserId =>
            _httpContextAccessor
                .HttpContext
                ?.User
                .FindFirstValue(ClaimTypes.NameIdentifier);

        public GetListingResponse GetListing(GetListingRequest request)
        {
            Listings? listings = _db.Listings
                .Include(l => l.Images)
                .Include(l => l.HostUser)
                .FirstOrDefault(l => l.Id == request.ListingId);

            if(listings == null)
                throw new Exception("Listing not found");
            
            HostInfo hostInfo = new HostInfo
            {
                HostId = listings.HostUser.Id,
                HostName = listings!.HostUser!.Name,
                HostEmail = listings!.HostUser!.EmailAddress
            };

            return new GetListingResponse { 
                    Title = listings.Title,
                    Description = listings.Description,
                    Size = listings.Size,
                    PricePerNight = listings.Price,
                    Photos = listings.Images.ToList(),
                    HostInfo = hostInfo
            };
            
        }
        public UpdateAndCreateListingResponse CreateListing(CreateListingRequest request)
        {
            try { 
                Listings listings = new Listings
                {
                    Id = Guid.NewGuid(),
                    Title = request.Title,
                    Description = request.Description,
                    City = request.City,
                    PostalCode = request?.PostalCode,
                    Country = request!.Country,
                    Price = request.PricePerNight,
                    Size = request.MaxGuests,
                    Host = Guid.Parse(CurrentUserId!),
                    Available = true,
                    CreatedAt = DateTime.UtcNow
                };

                _db.Listings.Add(listings);
                _db.SaveChanges();
                return new UpdateAndCreateListingResponse{ ListingId = listings.Id };
            }
            catch {
                throw new Exception("Error creating listing");
            }
        }
    }
}
