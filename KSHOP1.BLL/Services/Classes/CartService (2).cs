using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.DTOs.Responses;
using KSHOP1.DAL.Models;
using KSHOP1.DAL.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Classes
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        public CartService(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }
        public async Task<bool> AddToCartAsync(CartRequest cartRequest, string userId)
        {
            var newCart = new Cart
            {
                ProductId = cartRequest.ProductId,
                UserId = userId,
                Count = 1
            };
            return  await _cartRepository.AddAsync(newCart) > 0;


        }

        public async Task<CartSummaryResponse> GetCartByUserIdAsync(string userId)
        {
            var cartItems = await _cartRepository.GetCartByUserIdAsync(userId);
            var response = new CartSummaryResponse
            {
                Items = cartItems.Select(ci => new CartResponse
                {
                    ProductId = ci.ProductId,
                    ProductName = ci.Product.Name,
                    Count = ci.Count,
                    Price = ci.Product.Price,
                }).ToList(),
            };
            return response;


        }

        public async Task<bool> RemoveCartAsync(string userId)
        {
            return await _cartRepository.ClearCartAsync(userId);
        }
    }
}
