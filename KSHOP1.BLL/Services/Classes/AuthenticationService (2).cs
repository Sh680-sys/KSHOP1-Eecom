using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.DTOs.Responses;
using KSHOP1.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Classes
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IEmailSender _emailsender;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthenticationService(UserManager<ApplicationUser> userManager,
            IConfiguration configuration, IEmailSender emailsender,SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _configuration = configuration;
            _emailsender = emailsender;
            _signInManager = signInManager;
        }
        public async Task<UserRespose> LoginAsync(LoginRequest loginRequest)
        {
            var user = await _userManager.FindByEmailAsync(loginRequest.Email);
            if (user == null)
            {
                throw new Exception("Invalid email or password.");
            }
           var result= await _signInManager.CheckPasswordSignInAsync(user, loginRequest.Password, true);
            if (result.Succeeded)
            {
                return new UserRespose
                {
                    Token = await CreateTokenAsync(user)
                };
            }
            else if (result.IsLockedOut)
            {
                throw new Exception("Your account is locked. Please try again later.");
            }
            else if (result.IsNotAllowed)
            {
                throw new Exception("You are not allowed to log in. Please confirm your email.");
            }
            else
            {
                throw new Exception("Invalid email or password.");
            }

        }
        public async Task<string> ConfirmEmail(string token, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new Exception("User not found.");
            }
            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                return "Email confirmed successfully.";
            }
            else
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                throw new Exception(string.Join(", ", errors));
            }
        }

        public async Task<UserRespose> RegisterAsync(RegisterRequest registerRequest,HttpRequest Request) 
        {
            var user = new ApplicationUser()
            {
                UserName = registerRequest.UserName,
                Email = registerRequest.Email,
                PhoneNumber = registerRequest.PhoneNumber,
                FullName = registerRequest.FullName,
            };
            var Result = await _userManager.CreateAsync(user, registerRequest.Password);
            if (Result.Succeeded)

            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var escapeToken = Uri.EscapeDataString(token);
                var emailUrl = $"{Request.Scheme}://{Request.Host}/api/Identity/Acount/confirmEmail?token={escapeToken}&userId={user.Id}";
                await _userManager.AddToRoleAsync(user, "Customer");
                await _emailsender.SendEmailAsync(user.Email, "Confirm your email", $"<h1>Welcome{user.UserName} to Ecom App</h1>" +
                    $"<p>Please confirm your email by clicking the link below:</p>" +
                    $"<a href='{emailUrl}'>Confirm Email</a>");

                return new UserRespose
                {
                    //Email = user.Email,                  
                };
            }
            else
            {
                var errors = Result.Errors.Select(e => e.Description).ToList();
                throw new Exception(string.Join(", ", errors));
            }

        }

        private async Task<string> CreateTokenAsync(ApplicationUser user)
        {
            var clims = new List<Claim>()
            {
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.NameIdentifier,user.Id),

            };
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                clims.Add(new Claim(ClaimTypes.Role, role));
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("jwtOptions")["SecretKey"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                claims: clims,
                expires: DateTime.Now.AddDays(15),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public async Task<string> ForgotPasswordAsync(ForgotPasswordRequest forgotPasswordRequest)
        {
            var user = await _userManager.FindByEmailAsync(forgotPasswordRequest.Email);
            if (user == null)
            {
                throw new Exception("User not found.");
            }
            var code = Random.Shared.Next(1000, 9999).ToString();
            user.CodeResetPassword = code;
            user.CodeResetPasswordExpires = DateTime.UtcNow.AddMinutes(15);
            await _userManager.UpdateAsync(user);
            await _emailsender.SendEmailAsync(user.Email, "Reset Password",
                $"<h1>Reset Password</h1>" +
                $"<p>Your password reset code is: <strong>{code}</strong></p>" +
                $"<p>This code will expire in 15 minutes.</p>");
        
            return "Password reset code sent to your email.";
        }
        public async Task<string> ResetPasswordAsync(ResetPasswordRequest resetPasswordRequest)
        {
            var user = await _userManager.FindByEmailAsync(resetPasswordRequest.Email);
            if (user == null)
            {
                throw new Exception("User not found.");
            }
            if (user.CodeResetPassword !=resetPasswordRequest.Code || user.CodeResetPasswordExpires < DateTime.UtcNow)
            {
                throw new Exception("Invalid or expired reset code.");
            }
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, resetPasswordRequest.NewPassword);
            if (result.Succeeded)
            {
                await _emailsender.SendEmailAsync(resetPasswordRequest.Email, "Password Reset Successful",
                    "<h1>Password Reset Successful</h1>" +
                    "<p>Your password has been successfully reset.</p>");
                return "Password has been reset successfully.";
            }
            else
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                throw new Exception(string.Join(", ", errors));
            }




        }





        }
}
