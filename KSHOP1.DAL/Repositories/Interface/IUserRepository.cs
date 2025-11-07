using KSHOP1.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.DAL.Repositories.Interface
{
    public interface IUserRepository
    {
        Task<List<ApplicationUser>> GetAllUsersAsync();
        Task<ApplicationUser> GetUserByIdAsync(string id);
        Task<bool> BlockUserAsync(string id,int days);
        Task<bool> UnBlockUserAsync(string id);
        Task<bool> IsBlockUserAsync(string id);
        Task<bool> ChangeUserRoleAsync(string userId, string newRole);



    }
}
