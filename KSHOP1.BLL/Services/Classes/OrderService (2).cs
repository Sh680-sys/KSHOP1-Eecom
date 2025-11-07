using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.Models;
using KSHOP1.DAL.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Classes
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        public async Task<Order?> AddOrderAsync(Order order)
        {
            return await _orderRepository.AddOrderAsync(order);
        }

        public async Task<bool> ChangeStatusAsync(int orderId, OrderStatus newStatus)
        {
            return await _orderRepository.ChangeStatusAsync(orderId, newStatus);
        }

        public async Task<List<Order>> GetAllOrdersWithUserAsync(string userId)
        {
            return await _orderRepository.GetAllOrdersWithUserAsync(userId);

        }

        public async Task<List<Order>> GetByStatusAsync(OrderStatus status)
        {
            return await _orderRepository.GetByStatusAsync(status);
        }

        public async Task<Order?> GetUserByOrderIdAsync(int orderId)
        {
            return await _orderRepository.GetUserByOrderIdAsync(orderId);
        }
    }
}
