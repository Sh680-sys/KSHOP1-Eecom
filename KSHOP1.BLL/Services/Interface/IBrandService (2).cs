using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.DTOs.Responses;
using KSHOP1.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Interface
{
    public interface IBrandService : IGenericService<BrandRequest,BrandResponse,Brand>
    {
        Task<int> CreateWithFileAsync(BrandRequest request);
 
    }
}
