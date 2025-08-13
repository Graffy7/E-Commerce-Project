using System.ComponentModel.DataAnnotations;

namespace BestStoreMVC.Models
{
    public class RegisterDto
    {
        [Required(ErrorMessage ="FirstName field is Required"),MaxLength(100)]
        public String FirstName { get; set; } = "";


        [Required(ErrorMessage ="LastName Field is Requird"),MaxLength(100)]
        public String Lastname { get; set; } = "";


        [Required,EmailAddress,MaxLength(100)]
        public string Email { get; set; } = "";

        [Phone(ErrorMessage ="The Format of the Phone Number is Notvalid"),MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [Required,MaxLength(100)]
        public string Address { get; set; } = "";

        [Required,MaxLength(100)]
        public string Password { get; set; } = "";

        [Required(ErrorMessage ="The Confirm Password Field IS required")]
        [Compare("Password",ErrorMessage ="Conform Password and Password did not match")]
        public string ConfirmPassword { get; set; } = "";

    }
}
