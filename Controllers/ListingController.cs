using Microsoft.AspNetCore.Mvc;
using MiniBNB.Service;
using MiniBNB.Dtos.Listing.ListingRequest;
using MiniBNB.Dtos.Listing.ListingResponse;
using MiniBNB.Services;

namespace MiniBNB.Controllers
{
    [ApiController]
    [Route("api/listings")]
    public class ListingController : ControllerBase
    {
        private readonly JwtService _jwtService;
        private readonly ListingService _listingService;

        public ListingController(JwtService jwtService, ListingService listingService)
        {
            _jwtService = jwtService;
            _listingService = listingService;
        }
        [HttpGet("{id}")]
        public IActionResult GetListing(GetListingRequest request)
        {
            GetListingResponse response = _listingService.GetListing(request);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Listing not found." });
            }
            return Ok(new { success = true, listing = response });
        }
    }
}
