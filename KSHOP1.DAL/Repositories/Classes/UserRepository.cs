using KSHOP1.DAL.Models;
using KSHOP1.DAL.Repositories.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.DAL.Repositories.Classes
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserRepository(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<bool> BlockUserAsync(string id, int days)
        {
            var user = _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return false;
            }
            user.Result.LockoutEnd = DateTime.Now.AddDays(days);
            var result = await _userManager.UpdateAsync(user.Result);
            return result.Succeeded;
        }
        public async Task<bool> UnBlockUserAsync(string id)
        { 
            var user = _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return false;
            }
            user.Result.LockoutEnd = DateTime.Now;
            var result = await _userManager.UpdateAsync(user.Result);
            return result.Succeeded;

        }
        public async Task<bool> IsBlockUserAsync(string id)
        {
            var user = _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return false;
            }
            return user.Result.LockoutEnd.HasValue && user.Result.LockoutEnd > DateTime.Now;
        }
        public async Task<List<ApplicationUser>> GetAllUsersAsync()
        {
           return await _userManager.Users.ToListAsync();
        }
        public async Task<ApplicationUser> GetUserByIdAsync(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }
        public async Task<bool> ChangeUserRoleAsync(string userId, string newRole)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return false;
            }
            var currentRoles = await _userManager.GetRolesAsync(user);
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
            {
                return false;
            }
            var addResult = await _userManager.AddToRoleAsync(user, newRole);
            return addResult.Succeeded;

        }


    }
}
