using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.DAL.DTOs.Responses
{
    public class ReviewResponse
    {
        public int Id { get; set; }
        public int Rate { get; set; }
        public string Command { get; set; }
        public string FullName { get; set; }  
    }
}
