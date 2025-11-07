using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.DTOs.Responses;
using KSHOP1.DAL.Models;
using KSHOP1.DAL.Repositories.Classes;
using KSHOP1.DAL.Repositories.Interface;
using Mapster;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Classes
{
    public class ProductService : GenericService<ProductRequest, ProductResponse, Product>, IProductService
    {
        private readonly IFileService _fileService;
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository ProductRepository, IFileService fileService) : base(ProductRepository)
        {
            _fileService = fileService;
            _productRepository = ProductRepository;
        }

        public async Task<int> CreateWithFileAsync(ProductRequest request)
        {
            var entity = request.Adapt<Product>();
            entity.CreatedAt = DateTime.UtcNow;
            if (request.MainImage != null)
            {
                var imagePath = await _fileService.UploadFileAsync(request.MainImage);
                entity.MainImage = imagePath;
            }
            if (request.SubImages != null)
            {
                var imagePaths = await _fileService.UploadFilesAsync(request.SubImages);
                entity.SubImages = imagePaths.Select(img => new ProductImage { ImageName = img }).ToList();

            }
            return _productRepository.Add(entity);
        }
        public async Task<List<ProductResponse>> GetAllProducts(HttpRequest request, bool onlyActive = false, int pageNumber = 1, int pageSize = 5)
        {
            {
                var products = _productRepository.GetAllProductsWithImgesAsync();
                if (onlyActive)
                {
                    products = products.Where(p => p.Status == Status.Active).ToList();

                }
                var pageProduct = products.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

                return pageProduct.Select(p => new ProductResponse
                {
                    Name = p.Name,
                    Quantity = p.Quantity,
                    MainImagePath = $"{request.Scheme}://{request.Host}/images/{p.MainImage}",
                    SubImagesPath = p.SubImages.Select(img => $"{request.Scheme}://{request.Host}/images/ {img.ImageName}").ToList(),
                    Reviews = p.reviews.Select(rev => new ReviewResponse
                    {
                        Id = rev.Id,
                        Rate = rev.Rate,
                        Command = rev.Comment,
                        FullName = rev.User.FullName
                    }).ToList()
                }).ToList();


            }
        }
    }
}
