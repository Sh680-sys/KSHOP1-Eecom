using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.DTOs.Responses;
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
    public class CategoryService :GenericService<CategoryRequest, CategoryResponse, Category> , ICategoryService
    {

        
        public CategoryService(ICategoryRepository categoryRepository): base(categoryRepository)
        {
           
        }
       
    }
}
