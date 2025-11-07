using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.DTOs.Responses;
using KSHOP1.DAL.Models;
using KSHOP1   .DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Interface
{
    public interface ICategoryService : IGenericService<CategoryRequest, CategoryResponse, Category>
    {

    }
}
