 using Library.WebUI.Models.Books;
using Library.WebUI.Models.Categories;
using Library.WebUI.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace Library.WebUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BookController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BookController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Kategori dropdown'ini dolduran ortak yardimci metot.
        // Kategoriler cekilemezse bos liste atanir; view her durumda calisir.
        private async Task LoadCategoriesAsync()
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var responseMessage = await client.GetAsync("Category");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                ViewBag.Categories = JsonConvert.DeserializeObject<List<CategoryViewModel>>(jsonData);
            }
            else
            {
                ViewBag.Categories = new List<CategoryViewModel>();
            }
        }

        public async Task<ActionResult> Index(int page=1,string? search=null,int? categoryId= null)
        {
            
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var responseMessage = await client.GetAsync($"Book?page={page}&pageSize=10&search={search}&categoryId={categoryId}");
            ViewData["CurrentFilter"] = search;
            ViewData["CurrentCategory"] = categoryId;

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<PagedResultViewModel<BookViewModel>>(jsonData);
                await LoadCategoriesAsync();
        
                return View(values);
            }
            await LoadCategoriesAsync();
      
            var bosSonuc = new PagedResultViewModel<BookViewModel>
            {
                Items = new List<BookViewModel>()

            };
          
            return View(bosSonuc);
        }

        [HttpGet]
        public async Task<ActionResult> AddBook()
        {
            await LoadCategoriesAsync();
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> AddBook(AddBookViewModel model)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var jsonData = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("Book", content);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Kitap eklenemedi. Alanlari kontrol edin.");
            await LoadCategoriesAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<ActionResult> UpdateBook(int id)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var responseMessage = await client.GetAsync($"Book/{id}");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<UpdateBookViewModel>(jsonData);
                await LoadCategoriesAsync();
                return View(value);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<ActionResult> UpdateBook(UpdateBookViewModel model)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var jsonData = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("Book", content);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Kitap guncellenemedi. Alanlari kontrol edin.");
            await LoadCategoriesAsync();
            return View(model);
        }

        public async Task<ActionResult> DeleteBook(int id)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            await client.DeleteAsync($"Book/{id}");
            return RedirectToAction("Index");
        }
    }
}
