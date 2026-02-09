using Microsoft.AspNetCore.Mvc;
using MiniBNB.Services;
using MiniBNB.DTOs.Bookings;
using Microsoft.AspNetCore.Authorization;

namespace MiniBNB.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    [Authorize] // Require authenticated user for all booking actions
    public class BookingController : ControllerBase
    {
        private readonly BookingService _bookingService;

        public BookingController(BookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<CreateBookingResponse>> CreateBooking([FromBody] CreateBookingRequest request)
        {
            var booking = await _bookingService.CreateBookingAsync(request);
            return CreatedAtAction(nameof(GetBookingsForListing), new { listingId = booking.ListingId }, booking);
        }

        [Authorize]
        [HttpGet("listing/{listingId}")]
        public async Task<ActionResult<IEnumerable<ListingBookingResponse>>> GetBookingsForListing(Guid listingId)
        {
            var bookings = await _bookingService.GetBookingsForListingAsync(listingId);
            return Ok(bookings);
        }

        [Authorize]
        [HttpPut("{bookingId}/dates")]
        public async Task<ActionResult<UpdateBookingResponse>> UpdateBookingDates(
            Guid bookingId,
            [FromBody] UpdateBookingRequest request)
        {
            var updatedBooking = await _bookingService.UpdateBookingDatesAsync(bookingId, request);
            return Ok(updatedBooking);
        }

        [Authorize]
        [HttpPut("{bookingId}/status")]
        public async Task<IActionResult> UpdateBookingStatus(
            Guid bookingId,
            [FromBody] UpdateBookingStatusRequest request)
        {
            await _bookingService.UpdateBookingStatusAsync(bookingId, request);
            return NoContent();
        }

        [Authorize]
        [HttpPut("{bookingId}/cancel")]
        public async Task<IActionResult> CancelBooking(Guid bookingId)
        {
            var cancelRequest = new UpdateBookingStatusRequest { Status = Models.Status.Cancelled };
            await _bookingService.UpdateBookingStatusAsync(bookingId, cancelRequest);
            return NoContent();
        }

        [Authorize]
        [HttpPut("{bookingId}/confirm")]
        public async Task<IActionResult> ConfirmBooking(Guid bookingId)
        {
            var confirmRequest = new UpdateBookingStatusRequest { Status = Models.Status.Confirmed };
            await _bookingService.UpdateBookingStatusAsync(bookingId, confirmRequest);
            return NoContent();
        }

        [Authorize]
        [HttpPut("{bookingId}/complete")]
        public async Task<IActionResult> CompleteBooking(Guid bookingId)
        {
            var completeRequest = new UpdateBookingStatusRequest { Status = Models.Status.Completed };
            await _bookingService.UpdateBookingStatusAsync(bookingId, completeRequest);
            return NoContent();
        }
    }
}
