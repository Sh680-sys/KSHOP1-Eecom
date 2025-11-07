using KSHOP1.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.DAL.Repositories.Interface
{
    public interface ICartRepository
    {
       Task <int> AddAsync(Cart cart);
       Task<List<Cart>> GetCartByUserIdAsync(string userId);
       Task<bool> ClearCartAsync(string userId);

    }
}
