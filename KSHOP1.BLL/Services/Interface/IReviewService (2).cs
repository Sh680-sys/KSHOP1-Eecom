using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Interface
{
    public interface IReviewService
    {
       
        Task<bool> AddReviewAsync(ReviewRequest request, string UserId);

    }
}
