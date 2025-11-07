using Azure;
using Azure.Core;
using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.DTOs.Responses;
using KSHOP1.DAL.Models;
using KSHOP1.DAL.Repositories.Classes;
using KSHOP1.DAL.Repositories.Interface;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Classes
{
    public class GenericService<TRequest, TResponse, TEntity> : IGenericService<TRequest, TResponse, TEntity>
        where TEntity : BaseModel
        where TRequest : class
        where TResponse : class
    {
        private readonly IGenericRepository<TEntity> _genericRepository;
        public GenericService(IGenericRepository<TEntity> GenericRepository)
        {
            _genericRepository = GenericRepository;
        }
        public int Create(TRequest EntityRequest)
        {
            var entity = EntityRequest.Adapt<TEntity>();
            return _genericRepository.Add(entity);
        }

        public int Delete(int id)
        {
            var entity = _genericRepository.GetById(id);
            if (entity == null)
            {
                return 0;
            }
            return _genericRepository.Delete(entity);
        }

        public IEnumerable<TResponse> GetAll(bool onlyActive=false)
        {
            var entities = _genericRepository.GetAll();
            if (onlyActive)
            {
                entities = entities.Where(e => e.Status == Status.Active);
                
            }
            return entities.Adapt<IEnumerable<TResponse>>();
        }

        public TResponse? GetById(int id)
        {
            var entity = _genericRepository.GetById(id);
            if (entity == null)
            {
                return null;
            }
            return entity.Adapt<TResponse>();
        }

        public bool ToogleStatus(int id)
        {
            var entity = _genericRepository.GetById(id);
            if (entity == null)
            {
                return false;
            }
            entity.Status = entity.Status == Status.Active ? Status.Inactive : Status.Active;

            _genericRepository.Update(entity);
            return true;
        }

        public int Update(int id, TRequest EntityRequest)
        {
            var entity = _genericRepository.GetById(id);
            if (entity == null)
            {
                return 0;
            }
            var updatedEntity = EntityRequest.Adapt(entity);
            return _genericRepository.Update(updatedEntity);
        }
    }
}
