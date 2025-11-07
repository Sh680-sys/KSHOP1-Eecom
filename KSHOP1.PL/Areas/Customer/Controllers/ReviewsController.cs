using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KSHOP1.PL.Areas.Customer.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController (IReviewService reviewService)
        {
            _reviewService = reviewService;
        }
        [HttpPost("")]
        public async Task<IActionResult> AddReview (ReviewRequest request) 
        {
            var UserId= User.FindFirstValue(ClaimTypes.NameIdentifier);
           var result = await _reviewService.AddReviewAsync(request,UserId);
            return Ok(result);
        }

    }
}
