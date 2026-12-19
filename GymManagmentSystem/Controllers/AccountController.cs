using GymManagmentSystem.Entities.Identity;
using GymManagmentSystem.MailHelper;
using GymManagmentSystem.ModelView;
using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationsUser> _userManager;
        private readonly SignInManager<ApplicationsUser> _signInManager;
        private readonly IMailService _mailService;

        public AccountController(UserManager<ApplicationsUser> userManager, SignInManager<ApplicationsUser> signInManager , IMailService mailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mailService = mailService;
        }
        [HttpGet , AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost , AllowAnonymous , ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model )
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await _userManager.FindByEmailAsync(model.Email);
            if(user is not null)
            {
                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RemmberMe, lockoutOnFailure: true);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Account Locked . Try again Later");
                    return View(model);
                }
            }
            ModelState.AddModelError(string.Empty, "Invalid Email Or Password");
            return View(model);
        }

        [HttpPost ,  ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet , AllowAnonymous]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost , AllowAnonymous , ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if(user is not null)
            {

                //valid To Hour
                var token = _userManager.GeneratePasswordResetTokenAsync(user);

                //https://localhost:8080/Account/ResetPassword?emaill=sdjngmail.com&token=jhasjhdghxzcvh6
                var resetLink = Url.Action("ResetPassword" , "Account" , new {email = model.Email , token} , Request.Scheme);

                await _mailService.SendEmail(new Email()
                {
                    To = model.Email,
                    Subject = "Reset Your Password",
                    Body = EmilTemplates.ResetPassword(user.FirstName, resetLink!)
                });

            }
            return RedirectToAction(nameof(CheckYourInbox));
            
        }

        [HttpGet , AllowAnonymous]
        public IActionResult CheckYourInbox()
        {
            return View();
        }
        [HttpGet , AllowAnonymous]
        public IActionResult ResetPassword(string email , string token)
        {
            if (email is null || token is null)
                return BadRequest();

            return View(new ResetPasswordViewModel { Email = email, Token = token });
        }

        [HttpPost , ValidateAntiForgeryToken , AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null)
                return RedirectToAction(nameof(Login));
            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password Cahnged - Please Log in";
                return RedirectToAction(nameof(Login));
            }
            foreach(var error in result.Errors)
            
                ModelState.AddModelError(string.Empty, error.Description);
            
            return View(model);

        }
    }
}
