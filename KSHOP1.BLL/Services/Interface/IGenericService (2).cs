using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Interface
{
    public interface IGenericService<TRequest, TResponse,TEntity>
    {
        int Create(TRequest EntityRequest);
        IEnumerable<TResponse> GetAll(bool onlyActive=false);

        TResponse? GetById(int id);
        int Update(int id, TRequest EntityRequest);

        int Delete(int id);
        bool ToogleStatus(int id);
    }
}
