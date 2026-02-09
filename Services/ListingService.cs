using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using MiniBNB.Dtos.Listing.ListingRequest;
using MiniBNB.Dtos.Listing.ListingResponse;
using MiniBNB.Models;
using Models.AppDbContext;
using System.Linq;
using System.Security.Claims;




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
        public List<GetListingsResponse> GetAllListings()
        {

            List<GetListingsResponse> listings = _db.Listings.Select(l => new GetListingsResponse
            {
                Id = l.Id,
                Title = l.Title,
                Description = l.Description,
                Surface = l.Size,
                PricePerNight = l.Price,
                Photos = l.Images.ToList(),
                City = l.City,
                Address = l.Address,
                PostalCode = l.PostalCode,
                Country = l.Country,
                MaxGuests = l.MaxPersons ?? 0,
                Available = l.Available,
                Location = l.LocationTags ?? null,
                Equipment = l.EquipmentTags ?? null
            }).ToList();
            //_db.Listings
            //.Include(l => l.Images)
            //.Include(l => l.UserHostRoles)
            //.ThenInclude(uhr => uhr.Host)
            //.ToList();

            if (listings == null)
                throw new Exception("Listing not found");

            return listings;

        }

        public List<GetAListingResponse> GetListingsResponse()
        {

            List<GetAListingResponse>? listings = _db.Listings
                .Select(l => new GetAListingResponse
                {
                    Id = l.Id,
                    Title = l.Title,
                    Description = l.Description,
                    Surface = l.Size,
                    PricePerNight = l.Price,
                    Photos = l.Images.ToList(),
                    hostnames = l.UserHostRoles
                        .Where(uhr => uhr.Host != null)
                        .Select(uhr => uhr.Host.Name)
                        //.Concat(
                        //    l.UserHostRoles
                        //        .Where(uhr => uhr.CoHost != null)
                        //        .Select(uhr => uhr.CoHost!.Name)
                        //)
                        .ToList(),
                    City = l.City,
                    Address = l.Address,
                    PostalCode = l.PostalCode,
                    Country = l.Country,
                    MaxGuests = l.MaxPersons ?? 0,
                    Available = l.Available,
                    UpdatedAt = l.UpdatedAt,
                    Location = l.LocationTags ?? null,
                    Equipment = l.EquipmentTags ?? null
                })
                .ToList();

            if (listings == null)
                throw new Exception("Listing not found");

            return listings;

        }

        public GetListingResponse GetListing(GetListingRequest request)
        {
                  
            Listings? listings = _db.Listings
                .Include(l => l.Images)
                .Include(l => l.UserHostRoles)
                .ThenInclude(uhr => uhr.Host)
                .FirstOrDefault(l => l.Id == request.ListingId);
            
            if (listings == null)
                            throw new Exception("Listing not found");

            Guid  userHostId = listings!.UserHostRoles.First().HostId;
            
            Users Host = _db.Users
                            .FirstOrDefault(u => u.Id == userHostId)!;

            HostInfo hostInfo = new HostInfo
            {
                HostId = Host.Id,
                HostName = Host.Name,
                HostEmail = Host.EmailAddress
            };

            return new GetListingResponse { 
                    Title = listings.Title,
                    Description = listings.Description,
                    Surface = listings.Size,
                    PricePerNight = listings.Price,
                    Photos = listings.Images.Select(i => new ImagesDTO
                    {
                        Id = i.Id,
                        ImageUrl = i.ImageUrl,
                        IsCover = i.IsCover,
                        Order = i.Order,
                    }).ToList(),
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

                Users host = _db.Users
                                .SingleOrDefault(u => u.Id.ToString() == GetUserIdFromToken())!;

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
                    Available = request.Available,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    MaxPersons = request.MaxGuests,
                    LocationTags = request?.Location ?? null,
                    EquipmentTags = request?.Amenities ?? null   
                };

                UserHostRoles hostRoles = new UserHostRoles
                {
                    HostId = Guid.Parse(GetUserIdFromToken()),
                    Role = RolesEnum.Host,
                    ListingId = listings.Id
                };

                listings.UserHostRoles.Add(hostRoles);
                _db.UserHostRoles.Add(hostRoles);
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
                string CurrentUserId = GetUserIdFromToken();
                

                UserHostRoles? hostUser = _db.UserHostRoles
                                            .Include(uhr => uhr.Listing)
                                            .FirstOrDefault(uhr => uhr.HostId.ToString() == CurrentUserId && uhr.ListingId == request.ListingId 
                                            || uhr.CoHostId.ToString() == CurrentUserId && uhr.ListingId == request.ListingId);


                if (hostUser == null)
                    throw new Exception("Listing not found");

                Guid userHostId = hostUser.HostId;

                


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

                if (userHostId != Guid.Parse(CurrentUserId!))
                    throw new Exception("You are not the host of this listing");

                Listings listings = hostUser.Listing!;
                _db.Remove(listings);
                _db.SaveChanges();
            }
            catch
            {
                throw new Exception("Error updating listing");
            }
        }
        public UpdateAndCreateListingResponse UpdateListing(Guid ListingId, UpdateListingRequest request)
        {
            try
            {
                string CurrentUserId = GetUserIdFromToken();

                UserHostRoles? hostUser = _db.UserHostRoles
                                            .Include(uhr => uhr.Listing)
                                            .FirstOrDefault(uhr => uhr.HostId.ToString() == CurrentUserId && uhr.ListingId == ListingId
                                            || uhr.CoHostId.ToString() == CurrentUserId && uhr.ListingId == ListingId);

                if (hostUser == null)
                    throw new Exception("Listing not found");


                Guid userHostId = hostUser.HostId;

                Listings listings = hostUser.Listing!;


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

                if (userHostId != Guid.Parse(CurrentUserId!))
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
