using Library.EntityLayer.Identity;
using Library.WebUI.Models.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Library.WebUI.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult AccessDenied() => View();
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _singInManager;
        public AccountController(UserManager<AppUser> userManager , SignInManager<AppUser> signInManager) 
        {
            _singInManager = signInManager;
            _userManager = userManager;
        }

        
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Register() { 
        return View();
        }

        [HttpPost]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = new AppUser
            {
                UserName = model.UserName,
                Email = model.Email,
                Name = model.Name,
                Surname = model.Surname,
            };
            var result = await _userManager.CreateAsync(user,model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Member");
                return RedirectToAction("Index", "Home");
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(model);
            }
        }
        [HttpGet]
        public ActionResult Login() { return View(); }


        [HttpPost]
        public async Task<ActionResult> Login(LoginViewModel model) 
        {
            var result = await _singInManager.PasswordSignInAsync(model.UserName, model.Password,model.RememberMe,lockoutOnFailure:false);
            model.RememberMe = result.Succeeded;

            if (result.Succeeded) return RedirectToAction("Index","Home" );
            else ModelState.AddModelError("","Kullanıcı adı veya şifresi hatalı");
            return View(model);
        }
        public async Task<ActionResult> Logout()
        {
            await _singInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

    }
}
