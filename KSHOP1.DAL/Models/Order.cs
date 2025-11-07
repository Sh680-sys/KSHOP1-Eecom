using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.DAL.Models
{
    public enum OrderStatus
    {
        Pending=1,
        Approved=2,
        Shipped=3,
        Delivered=4,
        Cancelled=5
    }
    public enum PaymentMethod
    {
        Cash =1,
       Visa =2       
    }
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public DateTime OrderDate { get; set; } =DateTime.Now;
        public DateTime ShippingDate { get; set; }
        public decimal TotalAmount { get; set; }
        public  PaymentMethod  paymentMethod { get; set; }
        public OrderStatus Status { get; set; }=OrderStatus.Pending;
        public string? SessionId { get; set; }
        public string? TransactionId { get; set; } 
       public string ?CarrierName { get; set; }
         public string? TrackingNumber { get; set; }
        public ApplicationUser User { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
