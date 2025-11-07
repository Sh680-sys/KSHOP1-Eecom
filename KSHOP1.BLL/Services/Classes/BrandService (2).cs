using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.DTOs.Responses;
using KSHOP1.DAL.Models;
using KSHOP1.DAL.Repositories.Classes;
using KSHOP1.DAL.Repositories.Interface;
using Mapster;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Classes
{
    public class BrandService :GenericService<BrandRequest,BrandResponse,Brand>, IBrandService
    {
        private readonly IBrandRepository _BrandRepository;
        private readonly IFileService _fileService;

        public BrandService(IBrandRepository brandRepository,IFileService fileService) : base(brandRepository)
        {
            _BrandRepository = brandRepository;
            _fileService = fileService;
        }
        public async Task<int> CreateWithFileAsync(BrandRequest request)
        {
            var entity = request.Adapt<Brand>();
            entity.CreatedAt = DateTime.UtcNow;
            if (request.Image != null)
            {
                var imagePath = await _fileService.UploadFileAsync(request.Image);
                entity.Image = imagePath;
            }
            return _BrandRepository.Add(entity);


        }
    }
}
