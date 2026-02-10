using MiniBNB.Dtos.Listing.ListingRequest;
using MiniBNB.Dtos.Listing.ListingResponse;
using Models.AppDbContext;
using MiniBNB.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Authorization;
using MiniBNB.DTOs.Bookings;
using Microsoft.Extensions.Configuration.UserSecrets;




namespace MiniBNB.Services
{
    public class BookingService
    {
        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IListingService _listingService; // just for mocking in tests
        public BookingService(AppDbContext db, IHttpContextAccessor httpContextAccessor, IListingService listingService)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
            _listingService = listingService;
        }

        public async Task<CreateBookingResponse> CreateBookingAsync(
            CreateBookingRequest request)
        {
            Guid userId = Guid.Parse(_listingService.GetUserIdFromToken());

            if (request.StartDate >= request.EndDate)
                throw new ArgumentException("StartDate must be before EndDate.");

            if (request.StartDate.Date < DateTime.UtcNow.Date)
                throw new ArgumentException("Cannot book dates in the past.");

            var listingExists = await _db.Listings
                .AnyAsync(l => l.Id == request.ListingId);

            if (!listingExists)
                throw new KeyNotFoundException("Listing not found.");

            var hasOverlap = await _db.Bookings.AnyAsync(b =>
                b.ListingId == request.ListingId &&
                b.Status != Status.Cancelled &&
                (
                    request.StartDate < b.EndDate &&
                    request.EndDate > b.StartDate
                )
            );

            if (hasOverlap)
                throw new InvalidOperationException("Listing is already booked for the selected dates.");

            var booking = new Bookings
            {
                Id = Guid.NewGuid(),
                ListingId = request.ListingId,
                UserId = userId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Status = Status.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _db.Bookings.Add(booking);

            await _db.SaveChangesAsync();

            return new CreateBookingResponse
            {
                Id = booking.Id,
                ListingId = booking.ListingId,
                UserId = booking.UserId,
                StartDate = booking.StartDate,
                EndDate = booking.EndDate,
                Status = booking.Status.ToString(),
                CreatedAt = booking.CreatedAt
            };
        }

        public async Task<UpdateBookingResponse> UpdateBookingDatesAsync(
            Guid bookingId,
            UpdateBookingRequest request)
        {
            Guid userId = Guid.Parse(_listingService.GetUserIdFromToken());

            if (request.StartDate >= request.EndDate)
                throw new ArgumentException("StartDate must be before EndDate.");

            var booking = await _db.Bookings
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null)
                throw new KeyNotFoundException("Booking not found.");

            if (booking.UserId != userId)
                throw new UnauthorizedAccessException("You cannot modify this booking.");

            if (booking.Status != Status.Pending)
                throw new InvalidOperationException("Only pending bookings can be modified.");

            var hasOverlap = await _db.Bookings.AnyAsync(b =>
                b.ListingId == booking.ListingId &&
                b.Id != booking.Id &&
                b.Status != Status.Cancelled &&
                request.StartDate < b.EndDate &&
                request.EndDate > b.StartDate
            );

            if (hasOverlap)
                throw new InvalidOperationException("New dates overlap an existing booking.");

            booking.StartDate = request.StartDate;
            booking.EndDate = request.EndDate;
            booking.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return new UpdateBookingResponse
            {
                BookingId = booking.Id,
                StartDate = booking.StartDate,
                EndDate = booking.EndDate,
                Status = booking.Status.ToString(),
                UpdatedAt = booking.UpdatedAt
            };
        }

        public async Task UpdateBookingStatusAsync(
            Guid bookingId,
            UpdateBookingStatusRequest request)
        {
            Guid userId = Guid.Parse(_listingService.GetUserIdFromToken());

            var booking = await _db.Bookings
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null)
                throw new KeyNotFoundException("Booking not found.");

            if (booking.Status == Status.Cancelled)
                throw new InvalidOperationException("Cancelled bookings cannot be modified.");

            if (booking.UserId != userId)
                throw new UnauthorizedAccessException("You cannot modify this booking.");

            booking.Status = request.Status;
            booking.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
        }


        public async Task<List<ListingBookingResponse>> GetBookingsForListingAsync(
            Guid listingId)
        {
            var bookings = await _db.Bookings
                .Where(b => b.ListingId == listingId)
                .OrderBy(b => b.StartDate)
                .Select(b => new ListingBookingResponse
                {
                    Id = b.Id,
                    UserId = b.UserId,
                    StartDate = b.StartDate,
                    EndDate = b.EndDate,
                    Status = b.Status.ToString()
                })
                .ToListAsync();

            return bookings;
        }

    }
}