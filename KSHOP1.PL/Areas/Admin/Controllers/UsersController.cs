using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KSHOP1.PL.Areas.Admin.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmain")]

    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpGet("")]
        public async Task<IActionResult> GetAllUsers() => Ok(await _userService.GetAllUsersAsync());
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById([FromRoute]string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();
            return Ok(user);
        }
        [HttpPatch("Block/{id}/{days}")]
        public async Task<IActionResult> BlockUser([FromRoute]string id,[FromBody] int days)
        {
            var result = await _userService.BlockUserAsync(id, days);
            if (!result)
                return BadRequest("Could not block user.");
            return Ok("User blocked successfully.");
        }
        [HttpPatch("UnBlock/{id}")]
        public async Task<IActionResult> UnBlockUser([FromRoute]string id)
        {
            var result = await _userService.UnBlockUserAsync(id);
            if (!result)
                return BadRequest("Could not unblock user.");
            return Ok("User unblocked successfully.");
        }
        [HttpGet("IsBlocked/{id}")]
        public async Task<IActionResult> IsBlockUser([FromRoute]string id)
        {
            var isBlocked = await _userService.IsBlockUserAsync(id);
            return Ok(isBlocked);
        }
        [HttpPatch("ChangeRole/{userId}/{newRole}")]
        public async Task<IActionResult> ChangeUserRole([FromRoute]string userId, [FromBody] ChangeRoleRequest request)
        {
            var result = await _userService.ChangeUserRoleAsync(userId, request.newRole);
            if (!result)
                return BadRequest("Could not change user role.");
            return Ok("User role changed successfully.");
        }

    }
}
