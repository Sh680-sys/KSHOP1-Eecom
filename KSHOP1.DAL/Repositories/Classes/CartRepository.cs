using KSHOP1.DAL.Models;
using KSHOP1.DAL.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.DAL.Repositories.Classes
{
    public class CartRepository :ICartRepository
    {
        private readonly ApplicationDbContext _context;
        public CartRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<int> AddAsync(Cart cart)
        { 
             await _context.Carts.AddAsync(cart);
            return await _context.SaveChangesAsync();

        }

        public async Task<bool> ClearCartAsync(string userId)
        {
            var carts = _context.Carts.Where(c => c.UserId == userId).ToList();
            _context.Carts.RemoveRange(carts);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<Cart>> GetCartByUserIdAsync(string userId)
        {
         return await _context.Carts.Include(c=>c.Product).Where(c => c.UserId == userId).ToListAsync();
        }
    }
}
