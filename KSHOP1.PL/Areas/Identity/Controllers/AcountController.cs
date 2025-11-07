using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.DTOs.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KSHOP1.PL.Areas.Identity.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Identity")]
    public class AcountController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;

        public AcountController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;

        }
        [HttpPost("Register")]
        public async Task<ActionResult<UserRespose>> Register([FromForm] RegisterRequest registerRequest)
        {
            var result = await _authenticationService.RegisterAsync(registerRequest, Request);
            return Ok(result);
        }
        [HttpPost("Login")]
        public async Task<ActionResult<UserRespose>> Login([FromForm] LoginRequest loginRequest)
        {
            var result = await _authenticationService.LoginAsync(loginRequest);
            return Ok(result);
        }
        [HttpGet("confirmEmail")]
        public async Task<ActionResult<string>> Account([FromQuery] string token, [FromQuery] string userId)
        {
            var result = await _authenticationService.ConfirmEmail(token, userId);
            return Ok(result);
        }
        [HttpPost("forget-password")]
        public async Task<ActionResult<string>> ResetPasswordAsync([FromBody] ForgotPasswordRequest forgotPasswordRequest)
        {
            var result = await _authenticationService.ForgotPasswordAsync(forgotPasswordRequest);
            return Ok(result);

        }
        [HttpPatch("reset-password")]
        public async Task<ActionResult<string>> ResetPasswordAsync([FromBody] ResetPasswordRequest resetPasswordRequest)
        {
            var result = await _authenticationService.ResetPasswordAsync(resetPasswordRequest);
            return Ok(result);
        }

    }
}
