using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.DTOs.Responses;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Interface
{
    public interface ICheckOutSevice
    {
        Task<CheckOutResponse> ProcessPaymentAsync(CheckOutRequest checkOutRequest, string userId, HttpRequest httpRequest);
        Task<bool> HandlePaymentSuccessAsync(int orderId);


    }
}
