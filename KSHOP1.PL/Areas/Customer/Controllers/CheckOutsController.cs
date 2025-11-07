using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace KSHOP1.PL.Areas.Customer.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class CheckOutsController : ControllerBase
    {
        private readonly ICheckOutSevice _checkOutSevice;

        public CheckOutsController(ICheckOutSevice checkOutSevice)
        {
            _checkOutSevice = checkOutSevice;
        }
        [HttpPost]
       
        public async Task<IActionResult> Payment(CheckOutRequest checkOutRequest) 
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var response = await _checkOutSevice.ProcessPaymentAsync(checkOutRequest, userId, Request);
            if (response.Success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
        [HttpGet("Success/{order.Id}")]
        public async Task<IActionResult> Success([FromRoute] int orderId)
        {
            var result = await _checkOutSevice.HandlePaymentSuccessAsync(orderId);
            return Ok(result);
        }

    }
}
