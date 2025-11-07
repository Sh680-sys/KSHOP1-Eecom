using KSHOP1.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.DAL.Repositories.Interface
{
    public interface IProductRepository : IGenericRepository<Product>
    {
         Task DecreasQuantityAsync(List<(int productId, int quantity)> items);
         List<Product> GetAllProductsWithImgesAsync();


    }
}
