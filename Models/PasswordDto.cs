using System.ComponentModel.DataAnnotations;

namespace BestStoreMVC.Models
{
    public class PasswordDto
    {
        [Required(ErrorMessage = "The Confirm Password Field IS required"), MaxLength(100)]
        public string CurrentPassword { get; set; } = "";


        [Required(ErrorMessage = "The Confirm Password Field IS required"), MaxLength(100)]
        public string NewPassword { get; set; } = "";

        [Required(ErrorMessage = "The Confirm Password Field IS required")]
        [Compare("NewPassword", ErrorMessage = "Conform Password and Password did not match")]
        public string ConfirmPassword { get; set; } = "";
    }
}
