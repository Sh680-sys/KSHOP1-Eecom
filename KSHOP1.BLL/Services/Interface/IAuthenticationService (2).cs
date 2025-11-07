using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.DTOs.Responses;
using Microsoft.AspNetCore.Http;


namespace KSHOP1.BLL.Services.Interface
{
    public interface IAuthenticationService
    {
        Task<UserRespose> LoginAsync(LoginRequest loginRequest);
        Task<UserRespose> RegisterAsync(RegisterRequest registerRequest,HttpRequest httpRequest);
        Task<string> ConfirmEmail(string token, string userId);
        Task<string> ForgotPasswordAsync(ForgotPasswordRequest forgotPasswordRequest);
        Task<string> ResetPasswordAsync(ResetPasswordRequest resetPasswordRequest);


    }
}
