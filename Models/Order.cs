using Microsoft.EntityFrameworkCore;

namespace BestStoreMVC.Models
{
    public class Order
    {
        public int Id { get; set; }

        public String clientid { get; set; } = "";
        public ApplicationUser Client { get; set; } = null!;

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        [Precision(16, 2)]
        public decimal ShippingFee { get; set; }
        public String DelieveryAddress { get; set; } = "";
        public String PaymentMethods { get; set; } ="";
        public String PaymentStatus { get; set; } = "";

        public String PaymentDetails { get; set; } = "";

        public String OrderStatus { get; set; } = "";

        public DateTime CreatedAt { get; set; }

    }
}
