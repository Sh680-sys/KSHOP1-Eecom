using KSHOP1.DAL.Models;
using KSHOP1.DAL.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.DAL.Repositories.Classes
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly ApplicationDbContext _context;
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task DecreasQuantityAsync(List<(int productId, int quantity)> items)
        {
        var produtIds = items.Select(i => i.productId).ToList();
        var products = await _context.Products.Where(p => produtIds.Contains(p.Id)).ToListAsync();
            foreach (var item in products)
            {
               var itemToUpdate = items.FirstOrDefault(i => i.productId == item.Id);
                if (itemToUpdate != default)
                {
                    if (item.Quantity < itemToUpdate.quantity)
                    {
                        throw new Exception($"Insufficient quantity for product {item.Name}");
                    }
                    item.Quantity -= itemToUpdate.quantity;
                }   
                await _context.SaveChangesAsync();

            }

        }

        public  List<Product> GetAllProductsWithImgesAsync()
        {
            return _context.Products.Include(p=>p.SubImages).Include(r=>r.reviews).ThenInclude(u=>u.User).ToList();



        }
    }
}
