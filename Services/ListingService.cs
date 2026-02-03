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
                    Surface = listings.Size,
                    PricePerNight = listings.Price,
                    Photos = listings.Images.ToList(),
                    HostInfo = hostInfo,
                    City = listings.City,
                    Address = listings.Address,
                    PostalCode = listings?.PostalCode,
                    Country = listings.Country,
                    MaxGuests = listings?.MaxPersons ?? 0,
                    Available = listings?.Available ?? false,
                    Location = listings?.LocationTags ?? null,
                    Equipment = listings?.EquipmentTags ?? null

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
                    Address = request.Address,
                    PostalCode = request?.PostalCode,
                    Country = request!.Country,
                    Price = request.PricePerNight,
                    Size = request.Surface,
                    Host = Guid.Parse(CurrentUserId!),
                    Available = request.Available,
                    CreatedAt = DateTime.UtcNow,
                    MaxPersons = request.MaxGuests,
                    LocationTags = request?.Location ?? null,
                    EquipmentTags = request?.Amenities ?? null   
                };

                _db.Listings.Add(listings);
                _db.SaveChanges();
                return new UpdateAndCreateListingResponse{ ListingId = listings.Id };
            }
            catch {
                throw new Exception("Error creating listing");
            }
        }

        public void DeleteListing(DeleteListingRequest request)
        {
            try
            {
                Listings? listings = _db.Listings
                    .Include(l => l.Images)
                    .Include(l => l.HostUser)
                    .SingleOrDefault(l => l.Id == request.ListingId);

                if (listings == null)
                    throw new Exception("Listing not found");

                Users? hostUser = _db.Users
                    .Include(u => u.CoHostRoles)
                    .ThenInclude(chr => chr.Role)
                    .SingleOrDefault(u => u.Id == listings.Host);

                //Reomoved for now until roles are implemented

                /*if (hostUser != null)
                {
                    List<UserHostRoles> CoHostPermissions = hostUser.CoHostRoles.ToList();
                    foreach (var coHost in CoHostPermissions)
                    {
                        if (coHost.CoHostId == Guid.Parse(CurrentUserId!))
                        {
                            if (coHost.Role.Permission == PermissionEnum.UpdateListings)
                            {
                                _db.Update(listings);
                                _db.SaveChanges();
                                return new UpdateAndCreateListingResponse { ListingId = listings.Id };
                            }
                            else
                            {
                                throw new Exception("You do not have permission to manage this listing");
                            }
                        }
                    }
                }*/

                if (listings.Host != Guid.Parse(CurrentUserId!))
                    throw new Exception("You are not the host of this listing");


                _db.Remove(listings);
                _db.SaveChanges();
            }
            catch
            {
                throw new Exception("Error updating listing");
            }
        }
        public UpdateAndCreateListingResponse UpdateListing(UpdateListingRequest request)
        {
            try
            {

                
                Listings? listings = _db.Listings
                    .Include(l => l.Images)
                    .Include(l => l.HostUser)
                    .SingleOrDefault(l => l.Id == request.ListingId);

                if(listings == null)
                    throw new Exception("Listing not found");

                Users? hostUser = _db.Users
                    .Include(u => u.CoHostRoles)
                    .ThenInclude(chr => chr.Role)
                    .SingleOrDefault(u => u.Id == listings.Host);

                listings.Title = request.Title;
                listings.Description = request.Description;
                listings.City = request.City;  
                listings.Address = request.Address;
                listings.PostalCode = request?.PostalCode;
                listings.Country = request!.Country;
                listings.Price = request.PricePerNight;
                listings.Size = request.Surface;
                listings.Available = request.Available;
                listings.UpdatedAt = DateTime.UtcNow;
                listings.MaxPersons = request.MaxGuests;
                listings.LocationTags = request?.Location ?? null;
                listings.EquipmentTags = request?.Amenities ?? null;
                
                //Reomoved for now until roles are implemented
                
                /*if (hostUser != null)
                {
                    List<UserHostRoles> CoHostPermissions = hostUser.CoHostRoles.ToList();
                    foreach (var coHost in CoHostPermissions)
                    {
                        if (coHost.CoHostId == Guid.Parse(CurrentUserId!))
                        {
                            if (coHost.Role.Permission == PermissionEnum.UpdateListings)
                            {
                                _db.Update(listings);
                                _db.SaveChanges();
                                return new UpdateAndCreateListingResponse { ListingId = listings.Id };
                            }
                            else
                            {
                                throw new Exception("You do not have permission to manage this listing");
                            }
                        }
                    }
                }*/

                if (listings.Host != Guid.Parse(CurrentUserId!))
                    throw new Exception("You are not the host of this listing");

                
                _db.Update(listings);
                _db.SaveChanges();
                return new UpdateAndCreateListingResponse { ListingId = listings.Id };
            }
            catch
            {
                throw new Exception("Error updating listing");
            }
        }
    }
}
