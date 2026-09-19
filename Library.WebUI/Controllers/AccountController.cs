using Library.EntityLayer.Identity;
using Library.WebUI.Handlers;
using Library.WebUI.Models.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Text;
using System.Security.Claims;

namespace Library.WebUI.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult AccessDenied() => View();
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _singInManager;
        private readonly IHttpClientFactory _httpClientFactory;
        public AccountController(UserManager<AppUser> userManager , SignInManager<AppUser> signInManager,IHttpClientFactory httpClientFactory) 
        {
            _singInManager = signInManager;
            _userManager = userManager;
            _httpClientFactory = httpClientFactory;
        }

        
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Register() { 
        return View();
        }

        [HttpPost("Login")]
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
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByNameAsync(model.UserName);

            if (user == null) 
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı");
                return View(model); 
            }
            var passwordCheck = await _singInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!passwordCheck.Succeeded) 
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı");
                return View(model);
            }
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var loginContent = new StringContent(JsonConvert.SerializeObject(new {userName = model.UserName,password = model.Password}),Encoding.UTF8,"application/json");
            var apiResponse = await client.PostAsync("Auth/Login", loginContent);
            if (!apiResponse.IsSuccessStatusCode)
            {
                var errorBody = await apiResponse.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"API girişi başarısız: {apiResponse.StatusCode} - {errorBody}");
                return View(model);
            }
            var apiResult =  JsonConvert.DeserializeObject<ApiTokenResponse>(await apiResponse.Content.ReadAsStringAsync());
            if (apiResult == null || apiResult.Token == null || apiResult.RefreshToken == null)
            {
                ModelState.AddModelError("", "API girişi başarısız: Geçersiz yanıt");
                return View(model);
            }
            string apiToken = apiResult.Token;
            string apiRefreshToken = apiResult.RefreshToken;

            var claims = new List<Claim>
            { 
                new Claim(ApiClaims.Token,apiToken),
                new Claim(ApiClaims.RefreshToken, apiRefreshToken),
            new Claim(ApiClaims.Expiration, DateTime.UtcNow.AddMinutes(1).ToString("o")),
            };
            
            await _singInManager.SignInWithClaimsAsync(user,model.RememberMe, claims);
            return RedirectToAction("Index", "Home");
        }
    
        public async Task<ActionResult> Logout()
        {
            await _singInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

    }
}
