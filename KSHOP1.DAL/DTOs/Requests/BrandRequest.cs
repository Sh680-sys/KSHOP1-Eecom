using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.DAL.DTOs.Requests
{
    public class BrandRequest
    {
        public string Name { get; set; }
        public IFormFile? Image { get; set; }

    }
}
