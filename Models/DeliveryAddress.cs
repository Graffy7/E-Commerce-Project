using System.ComponentModel.DataAnnotations;

namespace BestStoreMVC.Models
{
    public class DeliveryAddress
    {
        [Required(ErrorMessage ="The Deleivery id is Required")]
        [MaxLength(200)]
        public string DelieveryAddress { get; set; } = "";
        public string PaymentMethod { get; set; } = "";

    }
}
