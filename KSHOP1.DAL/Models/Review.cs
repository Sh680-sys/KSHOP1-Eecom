using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.DAL.Models
{
    public class Review
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int productId { get; set; }
        public Product Product { get; set; }
        public int Rate { get; set; }
        public string? Comment { get; set; }
        public DateTime? ReviewDare { get; set; }
        public int Ordering {  get; set; } 



    }
}
