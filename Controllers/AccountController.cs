using BestStoreMVC.Models;
using BestStoreMVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace BestStoreMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IConfiguration configuration;
        public AccountController(UserManager<ApplicationUser> userManager,
                                 SignInManager<ApplicationUser> signinManager,
                                 IConfiguration configuration)
        {
            this.userManager = userManager;
            this.signInManager = signinManager;
            this.configuration = configuration;
        }
        public IActionResult Register()
        {
            if (signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto registerdto)
        {

            if (signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Home");
            }
            
            if (!ModelState.IsValid) 
            {
                return View(registerdto);

            }

            var user = new ApplicationUser()
            {
                FirstName=registerdto.FirstName,
                LarsttName=registerdto.Lastname,
                UserName=registerdto.Email,
                Email= registerdto.Email,
                PhoneNumber =registerdto.PhoneNumber,
                Address=registerdto.Address,
                CreatedAt=DateTime.Now,
            };
            var result=await userManager.CreateAsync(user,registerdto.Password);
            //succesfull user registartion
            if (result.Succeeded) 
            {
                // successful user registration
                await userManager.AddToRoleAsync(user, "client");

                //sign in new user
                 await signInManager.SignInAsync(user, false);

                return RedirectToAction("Index", "Home");
            
            }
            foreach (var error in result.Errors) 
            {
                ModelState.AddModelError("", error.Description);
            
            }


            return View(registerdto);
        }

        public async Task<IActionResult> Logout()
        {
            
            if (signInManager.IsSignedIn(User))
            {
                await signInManager.SignOutAsync();
            }

            return RedirectToAction("Index", "Home"); 
        }
        public IActionResult Login() 

        {
            if(signInManager.IsSignedIn(User))
                return RedirectToAction("Index", "Home");
            return View();
        
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto)

        {
            if (signInManager.IsSignedIn(User))
                return RedirectToAction("Index", "Home");
            if (!ModelState.IsValid)
            {
                return View(loginDto);
            }

            var result=await signInManager.PasswordSignInAsync(loginDto.Email, loginDto.Password,loginDto.RememberMe,false);

            if (result.Succeeded) 
            
            {
                return RedirectToAction("Index", "Home");

            }
            else 
            {

                ViewBag.ErrorMessage = "Invalid Login Attempt";
            }

            return View(loginDto);



        }
        [Authorize]
        public async Task<IActionResult> Profile() 
        {

            

            var appUser= await userManager.GetUserAsync(User);
            if(appUser == null) 
            {

                return RedirectToAction("Index", "Home");
            
            }

            var profileDto = new ProfileDto()
            {

                FirstName = appUser.FirstName,
                Lastname=appUser.LarsttName,
                Email=appUser .Email ?? "",
                Address = appUser.Address,
                PhoneNumber = appUser.PhoneNumber,
            };

            return View(profileDto);
        
        }


        [HttpPost]
        public async Task<IActionResult> Profile(ProfileDto profileDto)
        {

            
            if (!ModelState.IsValid) 
            {

                ViewBag.ErrorMessage = "Please Fill All the Required Fields With Valid Values";

                return View(profileDto);

            }
            //Get the Current User

            var appuser = await userManager.GetUserAsync(User);

            if (appuser == null) {
                
                return RedirectToAction("Index", "Home");
            }

            //Update the profile

            appuser.FirstName = profileDto.FirstName;
            appuser.LarsttName = profileDto.Lastname;
            appuser.Email = profileDto.Email;
            appuser.Address = profileDto.Address;
            appuser.PhoneNumber = profileDto.PhoneNumber;

            var result= await userManager.UpdateAsync(appuser);

            if (result.Succeeded) 
            {

                ViewBag.SuccesMessage = "Profile Updated Succesfully";

            }
            else { 
            
            ViewBag.ErrorMessage="Unable to Update the Profile :" + result.Errors.First().Description;
            
            }




                return View(profileDto);

        }

        public IActionResult Password() 
        { 

        return View();
        
        }

        [HttpPost]
        public async Task<IActionResult> Password(PasswordDto passworddto)
        {
            if (!ModelState.IsValid) 
            {


                return View();
            }

            //Get the Current User
            var appUser=await userManager.GetUserAsync(User);
            if (appUser == null) 
            {

                return RedirectToAction("Index","Home");
            }

            //Change the Password

            var result=await userManager.ChangePasswordAsync(appUser, passworddto.CurrentPassword,passworddto.NewPassword);

            if (result.Succeeded) 
            {

                ViewBag.SuccessMessage = "Password Changed Succesfully";
            
            }
            else
            
            {
                ViewBag.ErrorMessage = "Error" +result.Errors.First().Description;

            }
                return View();

        }
        public IActionResult AccessDenied()
        {

            return View("Index","Home");

        }

        public IActionResult ForgotPassword()
        {
            if (signInManager.IsSignedIn(User))
            {
                return View("Index", "Home");
            
            }
            return View();

        }
        [HttpPost]
        public async Task<IActionResult> ForgotPassword([Required,EmailAddress]string email)
        {
            if (signInManager.IsSignedIn(User))
            {
                return View("Index", "Home");

            }
            ViewBag.Email = email;

            if (!ModelState.IsValid) 
            {

                ViewBag.EmailError = ModelState["email"]?.Errors.First().ErrorMessage ?? "Invalid Email Address";
                return View();
            }

            var user= await userManager.FindByEmailAsync(email);
            if (user != null) 
            {
                //Generate the Reset Password Token
                var Token = await userManager.GeneratePasswordResetTokenAsync(user);
                string resetUrl = Url.ActionLink("ResetPassword", "Action", new { Token }) ?? "URL Error";


                // send url by email
                string senderName = configuration["BrevoSettings:SenderName"] ?? "";
                string senderEmail = configuration["BrevoSettings:SenderEmail"] ?? "";
                string username = user.FirstName + " " + user.LarsttName;
                string subject = "Password Reset";
                string message = "Dear " + username + ",\n\n" +
                                 "You can reset your password using the following link:\n\n" +
                                 resetUrl + "\n\n" +
                                 "Best Regards";

                EmailSender.SendEmail(senderName, senderEmail, username, email, subject, message);
            }
            ViewBag.SuccessMessage = "Please Check on the Email click on the PasswordResetLink";
            
            


            return View();

        }










    }
}





