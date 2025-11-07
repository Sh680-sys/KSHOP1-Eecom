using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KSHOP1.PL.Areas.Admin.Controllers
{

    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmain")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("Status/{orderStatus}")]
        public async Task<IActionResult> GetOrderByStatus(OrderStatus orderStatus)
        {
            var orders = await _orderService.GetByStatusAsync(orderStatus);
            return Ok(orders);

        }
        [HttpPatch("change - Status /{orderId}")]
        public async Task<IActionResult> ChangeStatusAsync([FromRoute] int orderId, [FromBody] OrderStatus newOrderStatus)
        {
            var result = await _orderService.ChangeStatusAsync(orderId, newOrderStatus);
            return Ok(new { message = "Status Is Changed"});



        }




    } }
