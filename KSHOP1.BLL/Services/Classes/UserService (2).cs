using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Responses;
using KSHOP1.DAL.Models;
using KSHOP1.DAL.Repositories.Interface;
using Mapster;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Classes
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(IUserRepository userRepository,UserManager<ApplicationUser> userManager)
        {
            _userRepository = userRepository;
            _userManager = userManager;
        }

        public Task<bool> BlockUserAsync(string id, int days)
        {
            return _userRepository.BlockUserAsync(id, days);
        }

        public async Task<List<UserDTO>> GetAllUsersAsync()
        {
            var users= await _userRepository.GetAllUsersAsync();
            var userDTOs = new List<UserDTO>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userDTOs.Add(new UserDTO
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    RoleName = roles.FirstOrDefault()
                });               
            }
            return userDTOs;
        }
        public async Task<UserDTO> GetUserByIdAsync(string id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            return  user.Adapt<UserDTO>();
        }
        public async  Task<bool> IsBlockUserAsync(string id)
        {
            return await _userRepository.IsBlockUserAsync(id);
        }
        public async Task<bool> UnBlockUserAsync(string id)
        {
            return await _userRepository.UnBlockUserAsync(id);
        }
        public async Task<bool> ChangeUserRoleAsync(string userId, string newRole)
        { 
            return await _userRepository.ChangeUserRoleAsync(userId, newRole);

        }

    }
}
