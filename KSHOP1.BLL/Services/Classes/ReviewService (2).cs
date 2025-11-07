using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.Models;
using KSHOP1.DAL.Repositories.Interface;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Classes
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IOrderRepository _orderRepository;

        public ReviewService(IReviewRepository reviewRepository,IOrderRepository orderRepository)
        {
            _reviewRepository = reviewRepository;
            _orderRepository = orderRepository;
        }
        public async Task<bool> AddReviewAsync(ReviewRequest request, string UserId)
        {
            var hasProduct = await _orderRepository.UserHasApprovedOrderForProductAsync(UserId,request.ProductId);
            if (!hasProduct) return  false;
            
            var alredyReview = await _reviewRepository.HasUserReviewedProduct(UserId,request.ProductId);
                if (alredyReview) return false;
               
                var review = request.Adapt<Review>();
             await _reviewRepository.AddReviewAsync(review, UserId);
            return true;
                 
        }
    }
}
