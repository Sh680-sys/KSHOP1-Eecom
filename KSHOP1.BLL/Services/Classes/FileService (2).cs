using KSHOP1.BLL.Services.Interface;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Classes
{
    public class FileService : IFileService
    {
        public async Task<string> UploadFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File is null or empty", nameof(file));
            }
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot", "images", fileName);
            using (var stream=File.Create(filePath))
            {
                await file.CopyToAsync(stream);
            }

            return fileName;
        }
        public async Task<List<string>> UploadFilesAsync(List<IFormFile> formFiles) {
            {
                var fileNames = new List<string>();
                foreach (var file in formFiles)
                {
                    if (file == null || file.Length == 0)
                    {
                        throw new ArgumentException("File is null or empty", nameof(file));
                    }
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                    using (var stream = File.Create(filePath))
                    {
                        await file.CopyToAsync(stream);
                    }
                    fileNames.Add(fileName);

                }
                return fileNames;
            }



        }
    }
}
