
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
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;
        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Order?> AddOrderAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order?> GetUserByOrderIdAsync(int orderId)
        {
            var order = await _context.Orders.Include(o => o.User).FirstOrDefaultAsync(o => o.Id == orderId);
            return order;
        }
        public async Task<List<Order>> GetAllOrdersWithUserAsync(string userId)
        {
            return await _context.Orders.Include(o => o.User).Where(o => o.UserId == userId).OrderByDescending(o => o.OrderDate).ToListAsync();
        }


        public async Task<List<Order>> GetByStatusAsync(OrderStatus status)
        {
            return await _context.Orders.Where(o => o.Status == status).OrderByDescending(o => o.OrderDate).ToListAsync();
        }
        public async Task<bool> ChangeStatusAsync(int orderId, OrderStatus newStatus)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null)
                return false;
            order.Status = newStatus;
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> UserHasApprovedOrderForProductAsync (string userId, int ProductId)
            {
            return await _context.Orders.Include(o=>o.OrderItems).AnyAsync(u=>u.UserId == userId && u.Status ==OrderStatus.Approved && u.OrderItems.Any(p=>p.ProductId == ProductId));


            }



    }
}
