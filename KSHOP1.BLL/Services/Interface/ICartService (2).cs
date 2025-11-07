using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Interface
{
    public interface ICartService
    {
        Task<bool> AddToCartAsync(CartRequest cartRequest, string userId);
       Task< CartSummaryResponse> GetCartByUserIdAsync(string userId);
        Task<bool> RemoveCartAsync(string userId);



    }
}
