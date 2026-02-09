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
                HostEmail = Host.EmailAddress,
                joinedYear = Host.CreatedAt
            };

            var listingImages = new List<ListingImageResponse>();

            if (listings.Images != null)
            {
                foreach (ListingImages image in listings.Images)
                {
                    listingImages.Add(new ListingImageResponse
                    {
                        Id = image.Id,
                        ImageUrl = image.ImageUrl,
                        IsCover = image.IsCover,
                        Order = image.Order
                    });
                }
            }

            return new GetListingResponse { 
                    Id = listings.Id,
                    Title = listings.Title,
                    Description = listings.Description,
                    Surface = listings.Size,
                    PricePerNight = listings.Price,
                    Photos = listingImages,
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
            try
            {
                var userId = Guid.Parse(GetUserIdFromToken());

                Users host = _db.Users
                                .Single(u => u.Id == userId);

                Listings listings = new Listings
                {
                    Id = Guid.NewGuid(),
                    Title = request.Title,
                    Description = request.Description,
                    City = request.City,
                    Address = request.Address,
                    PostalCode = request.PostalCode,
                    Country = request.Country,
                    Price = request.PricePerNight,
                    Size = request.Surface,
                    Available = request.Available,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    MaxPersons = request.MaxGuests,
                    LocationTags = request.Location,
                    EquipmentTags = request.Amenities
                };

                // Host role
                UserHostRoles hostRoles = new UserHostRoles
                {
                    HostId = userId,
                    Role = RolesEnum.Host,
                    ListingId = listings.Id
                };

                listings.UserHostRoles.Add(hostRoles);
                _db.UserHostRoles.Add(hostRoles);

                
                string imagesBasePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "images",
                    "listings",
                    listings.Id.ToString()
                );

                Directory.CreateDirectory(imagesBasePath);

                foreach (CreateImageRequest image in request.Images)
                {
                    var imageId = Guid.NewGuid();
                    var fileName = $"{imageId}.jpg"; // or detect mime type later
                    var filePath = Path.Combine(imagesBasePath, fileName);

                    // Save image bytes to disk
                    File.WriteAllBytes(filePath, image.ImageData);

                    ListingImages listingImage = new ListingImages
                    {
                        Id = imageId,
                        ListingId = listings.Id,
                        ImageUrl = $"/images/listings/{listings.Id}/{fileName}",
                        IsCover = image.IsCover,
                        Order = image.Order,
                        CreatedAt = DateTime.UtcNow
                    };

                    _db.ListingImages.Add(listingImage);
                }

                _db.Listings.Add(listings);
                _db.SaveChanges();

                return new UpdateAndCreateListingResponse
                {
                    ListingId = listings.Id
                };
            }
            catch (Exception ex)
            {
                // log ex if you want
                throw new Exception("Error creating listing");
            }
        }


        public void DeleteListing(DeleteListingRequest request)
        {
            try
            {
                string currentUserId = GetUserIdFromToken();

                // Load listing with images
                UserHostRoles? hostUser = _db.UserHostRoles
                    .Include(uhr => uhr.Listing)
                        .ThenInclude(l => l.Images) // include images
                    .FirstOrDefault(uhr =>
                        (uhr.HostId.ToString() == currentUserId || uhr.CoHostId.ToString() == currentUserId)
                        && uhr.ListingId == request.ListingId);

                if (hostUser == null)
                    throw new Exception("Listing not found");

                if (hostUser.HostId != Guid.Parse(currentUserId))
                    throw new Exception("You are not the host of this listing");

                Listings listings = hostUser.Listing!;

                if (hostUser.CoHostId != null)
                {
                    PermissionEnum[] permissionsEnum = hostUser.Permissions;
                    if (permissionsEnum != null)
                    {
                        bool hasupdatePermission = permissionsEnum.Contains(PermissionEnum.UpdateListings);
                        if (hasupdatePermission == false)
                        {
                            throw new Exception("you do not have permission to delete this listing");
                        }
                    }
                    else
                    {
                        throw new Exception("you do not have permission to delete this listing");
                    }
                }

                // Delete image files from disk
                if(listings.Images != null){
                    foreach (var image in listings.Images)
                    {
                        if (!string.IsNullOrEmpty(image.ImageUrl))
                        {
                            // Construct the full path
                            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", image.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

                            if (File.Exists(fullPath))
                            {
                                File.Delete(fullPath);
                            }
                        }
                    }
                }

                // Optionally delete the listing folder if you store images per listing
                string listingFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "listings", listings.Id.ToString());
                if (Directory.Exists(listingFolder))
                {
                    Directory.Delete(listingFolder, true); // recursive delete
                }

                // Remove listing from DB
                _db.Remove(listings);
                _db.SaveChanges();
            }
            catch
            {
                throw new Exception("Error deleting listing");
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

                if (userHostId != Guid.Parse(CurrentUserId!))
                    throw new Exception("You are not the host of this listing");



                Listings listings = hostUser.Listing!;

                var existingImages = _db.ListingImages
                    .Where(li => li.ListingId == listings.Id)
                    .ToList();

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

                if (hostUser.CoHostId != null)
                {
                    PermissionEnum[] permissionsEnum = hostUser.Permissions;
                    if (permissionsEnum != null)
                    {
                        bool hasupdatePermission = permissionsEnum.Contains(PermissionEnum.UpdateListings);
                        if (hasupdatePermission == false)
                        {
                            throw new Exception(CurrentUserId + " does not have permissions to update this listing");
                        }
                    }
                    else
                    {
                        throw new Exception(CurrentUserId + " does not have permissions to update this listing");
                    }
                }

                string imagesBasePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "images",
                    "listings",
                    listings.Id.ToString()
                );

                Directory.CreateDirectory(imagesBasePath);

                var incomingImageIds = request.Images
                    .Where(i => i.Id.HasValue)
                    .Select(i => i.Id!.Value)
                    .ToHashSet();

                var imagesToDelete = existingImages
                    .Where(img => !incomingImageIds.Contains(img.Id))
                    .ToList();

                //delete images from disk and db that were not specified in the update request
                foreach (var img in imagesToDelete)
                {
                    var filePath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        img.ImageUrl.TrimStart('/')
                    );

                    if (File.Exists(filePath))
                        File.Delete(filePath);

                    _db.ListingImages.Remove(img);
                }

                //update images
                foreach (var image in request.Images.Where(i => i.Id.HasValue))
                {
                    var dbImage = existingImages.Single(i => i.Id == image.Id);

                    dbImage.Order = image.Order;
                    dbImage.IsCover = image.IsCover;

                    if (image.ImageData != null && image.ImageData.Length > 0)
                    {
                        var filePath = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            dbImage.ImageUrl.TrimStart('/')
                        );

                        File.WriteAllBytes(filePath, image.ImageData);
                    }
                }

                //add new images
                foreach (var image in request.Images.Where(i => !i.Id.HasValue))
                {
                    if (image.ImageData == null)
                        throw new Exception("Image data missing");

                    var imageId = Guid.NewGuid();
                    var fileName = $"{imageId}.jpg";
                    var filePath = Path.Combine(imagesBasePath, fileName);

                    File.WriteAllBytes(filePath, image.ImageData);

                    _db.ListingImages.Add(new ListingImages
                    {
                        Id = imageId,
                        ListingId = listings.Id,
                        ImageUrl = $"/images/listings/{listings.Id}/{fileName}",
                        IsCover = image.IsCover,
                        Order = image.Order,
                        CreatedAt = DateTime.UtcNow
                    });
                }


                _db.Update(listings);
                _db.SaveChanges();
                return new UpdateAndCreateListingResponse { ListingId = listings.Id };
            }
            catch
            {
                throw new Exception("Error updating listing");
            }
        }
    

    public FilterListingsResponse FilterListings(FilterListingsRequest request)
        {
            // Start query
            var query = _db.Listings
                .Include(l => l.Images)
                .Include(l => l.UserHostRoles)
                    .ThenInclude(uhr => uhr.Host)
                .AsQueryable();

            // ===== Apply filters =====
            if (!string.IsNullOrWhiteSpace(request.City))
                query = query.Where(l => l.City.ToLower().Contains(request.City.ToLower()));

            if (!string.IsNullOrWhiteSpace(request.Country))
                query = query.Where(l => l.Country.ToLower() == request.Country.ToLower());

            if (request.PriceMin.HasValue)
                query = query.Where(l => l.Price >= request.PriceMin.Value);

            if (request.PriceMax.HasValue)
                query = query.Where(l => l.Price <= request.PriceMax.Value);

            if (request.MaxGuests.HasValue)
                query = query.Where(l => l.MaxPersons >= request.MaxGuests.Value);

            if (request.Available.HasValue)
                query = query.Where(l => l.Available == request.Available.Value);

            if (request.SurfaceMin.HasValue)
                query = query.Where(l => l.Size >= request.SurfaceMin.Value);

            if (request.SurfaceMax.HasValue)
                query = query.Where(l => l.Size <= request.SurfaceMax.Value);

            // Location tags filter (all tags in request must exist in listing)
            if (request.LocationTags != null && request.LocationTags.Any())
                query = query.Where(l => l.LocationTags != null && request.LocationTags.All(tag => l.LocationTags.Contains(tag)));

            // Equipment tags filter (all requested amenities must exist)
            if (request.EquipmentTags != null && request.EquipmentTags.Any())
                query = query.Where(l => l.EquipmentTags != null && request.EquipmentTags.All(tag => l.EquipmentTags.Contains(tag)));

            // ===== Sorting =====
            query = (request.SortBy, request.SortOrder) switch
            {
                (ListingSortBy.Price, SortOrder.Ascending) => query.OrderBy(l => l.Price),
                (ListingSortBy.Price, SortOrder.Descending) => query.OrderByDescending(l => l.Price),
                (ListingSortBy.Surface, SortOrder.Ascending) => query.OrderBy(l => l.Size),
                (ListingSortBy.Surface, SortOrder.Descending) => query.OrderByDescending(l => l.Size),
                (ListingSortBy.MaxGuests, SortOrder.Ascending) => query.OrderBy(l => l.MaxPersons),
                (ListingSortBy.MaxGuests, SortOrder.Descending) => query.OrderByDescending(l => l.MaxPersons),
                (ListingSortBy.CreatedAt, SortOrder.Ascending) => query.OrderBy(l => l.CreatedAt),
                (ListingSortBy.CreatedAt, SortOrder.Descending) => query.OrderByDescending(l => l.CreatedAt),
                _ => query.OrderBy(l => l.Price)
            };
            if (request.PageSize == 0)
                request.PageSize = 10;
            // ===== Pagination =====
            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)request.PageSize);
            if (request.Page == 0)
                request.Page = 1;
            var listingsPage = query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            // ===== Map to DTO =====
            var listingResponses = listingsPage.Select(l =>
            {
                var host = l.UserHostRoles.First().Host;

                return new GetListingResponse
                {
                    HostInfo = new HostInfo
                    {
                        HostId = host.Id,
                        HostName = host.Name,
                        HostEmail = host.EmailAddress
                    },
                    Title = l.Title,
                    Description = l.Description,
                    City = l.City,
                    Address = l.Address,
                    PostalCode = l.PostalCode,
                    Country = l.Country,
                    PricePerNight = l.Price,
                    MaxGuests = l.MaxPersons,
                    Price = l.Price,
                    Surface = l.Size,
                    Available = l.Available,
                    Location = l.LocationTags,
                    Equipment = l.EquipmentTags,
                    Photos = l.Images.Select(img => new ListingImageResponse
                    {
                        Id = img.Id,
                        ImageUrl = img.ImageUrl,
                        IsCover = img.IsCover,
                        Order = img.Order
                    }).ToList()
                };
            }).ToList();
            
            // ===== Return paginated response =====
            return new FilterListingsResponse
            {
                Page = request.Page,
                PageSize = request.PageSize,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Listings = listingResponses
            };
        }

        public AssignCoHostResponse AssignCoHost(AssignCoHostRequest request)
        {
            string currentUserId = GetUserIdFromToken();
            Guid currentUserGuid = Guid.Parse(currentUserId);

            var hostRole = _db.UserHostRoles
                .FirstOrDefault(uhr =>
                    uhr.ListingId == request.ListingId &&
                    uhr.HostId == currentUserGuid &&
                    uhr.CoHostId == null &&
                    uhr.Role == RolesEnum.Host
                );

            if (hostRole == null)
                throw new Exception("You are not the host of this listing");

            var coHostUser = _db.Users.FirstOrDefault(u => u.Id == request.CoHostUserId);
            if (coHostUser == null)
                throw new Exception("User not found");

            bool alreadyAssigned = _db.UserHostRoles.Any(uhr =>
                uhr.ListingId == request.ListingId &&
                uhr.CoHostId == request.CoHostUserId
            );

            if (alreadyAssigned)
                throw new Exception("This user is already a cohost for this listing");

            var coHostRole = new UserHostRoles
            {
                Id = Guid.NewGuid(),
                HostId = currentUserGuid,
                CoHostId = request.CoHostUserId,
                ListingId = request.ListingId,
                Role = RolesEnum.User,
                Permissions = request.Permissions
            };

            _db.UserHostRoles.Add(coHostRole);
            _db.SaveChanges();

            return new AssignCoHostResponse
            {
                ListingId = request.ListingId,
                CoHostUserId = request.CoHostUserId,
                Permissions = request.Permissions
            };
        }

    }
}
