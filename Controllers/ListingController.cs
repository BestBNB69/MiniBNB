using Microsoft.AspNetCore.Mvc;
using MiniBNB.Service;
using MiniBNB.Dtos.Listing.ListingRequest;
using MiniBNB.Dtos.Listing.ListingResponse;
using MiniBNB.Services;
using Microsoft.AspNetCore.Authorization;
using MiniBNB.Models;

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
        [HttpGet()]
        public IActionResult GetAllListings()
        {
            List<GetListingsResponse> response = _listingService.GetAllListings();
            if (response == null)
            {
                return NotFound(new { success = false, message = "Listing not found." });
            }
            return Ok(response);
        }

        [HttpGet("dash")]
        public IActionResult GetDashListings()
        {
            List<GetAListingResponse> response = _listingService.GetListingsResponse();
            if (response == null)
            {
                return NotFound(new { success = false, message = "Listing not found." });
            }
            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult GetListing(Guid id)
        {
            GetListingRequest request = new GetListingRequest { ListingId = id };
            GetListingResponse response = _listingService.GetListing(request);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Listing not found." });
            }
            return Ok(new { success = true, listing = response });
        }

        [Authorize]
        [HttpPost]
        public IActionResult CreateListing(CreateListingRequest request)
        {
            try
            {
                UpdateAndCreateListingResponse response = _listingService.CreateListing(request);
                return Ok(new { success = true, message = "Create listing endpoint." });
            }
            catch
            {
                return StatusCode(500, new { success = false, message = "Error creating listing." });

            }
        }

        [Authorize]
        [HttpPut("{id}")]
        public IActionResult UpdateListing(Guid id, UpdateListingRequest request)
        {
            try
            {
                UpdateAndCreateListingResponse response = _listingService.UpdateListing(id, request);
                return Ok(new { success = true, message = "Update listing endpoint." });
            }
            catch
            {
                return StatusCode(500, new { success = false, message = "Error updating listing." });
            }
        }

        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult DeleteListing(Guid id)
        {
            try
            {
                DeleteListingRequest request = new DeleteListingRequest { ListingId = id };
                _listingService.DeleteListing(request);
                return Ok(new { success = true, message = "Delete listing endpoint." });
            }
            catch
            {
                return StatusCode(500, new { success = false, message = "Error deleting listing." });
            }
        }
        [Authorize]
        [HttpPost("filter")]
        public IActionResult FilterListing(FilterListingsRequest request)
        {
            try
            {
                FilterListingsResponse response = _listingService.FilterListings(request);
                return Ok(new { success = true, PaginatedListings = response });
            }
            catch
            {
                return StatusCode(500, new { success = false, message = "Error Paginating Listings" });
            }
        }

        [Authorize]
        [HttpPost("cohost")]
        public IActionResult AssignCoHost(AssignCoHostRequest request)
        {
            try
            {
                AssignCoHostResponse response = _listingService.AssignCoHost(request);
                return Ok(new { success = true, CoHost = response });
            }
            catch
            {
                return StatusCode(500, new { success = false, Exception = "Error assigning CoHost" });
            }
        }
    }

    }
