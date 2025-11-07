using KSHOP1.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace KSHOP1.DAL.DTOs.Responses
{
    public class ProductResponse
    {
        public string Name { get; set; }
        public string Description { get; set;}
        public int Quantity { get; set; }

        [JsonIgnore]
        public string MainImage { get; set; }

        public string MainImagePath {  get; set; }
      
        public List<string> SubImagesPath { get; set; }= new List<string>();
        public List <ReviewResponse> Reviews { get; set; } = new List<ReviewResponse>();



    }
}
