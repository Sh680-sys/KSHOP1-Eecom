using KSHOP1.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.DAL.Repositories.Interface
{
    public interface IOrderRepository
    {
        Task<Order?>GetUserByOrderIdAsync(int orderId);
        Task<Order?> AddOrderAsync(Order order);
        Task<List<Order>> GetAllOrdersWithUserAsync(string userId);
        Task<List<Order>> GetByStatusAsync(OrderStatus status);
        Task<bool> ChangeStatusAsync(int orderId, OrderStatus newStatus);
        Task<bool> UserHasApprovedOrderForProductAsync(string userId, int ProductId);




    }
}
