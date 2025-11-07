using KSHOP1.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.DAL.Repositories.Interface
{
    public interface IReviewRepository
    {
        Task <bool> HasUserReviewedProduct(string userId, int productId);
        Task AddReviewAsync(Review review, string userId);

    }
}
