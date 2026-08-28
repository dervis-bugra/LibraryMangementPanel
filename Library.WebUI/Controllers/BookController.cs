 using Library.WebUI.Models.Books;
using Library.WebUI.Models.Categories;
using Microsoft.AspNetCore.Authorization;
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

        public async Task<ActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var responseMessage = await client.GetAsync("Book");


            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<BookViewModel>>(jsonData);
                return View(values);
            }
            return View(new List<BookViewModel>());
        }

        [HttpGet]
        public async Task<ActionResult> AddBook() 
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var responseMessage = await client.GetAsync("Category");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values =JsonConvert.DeserializeObject<List<CategoryViewModel>>(jsonData);
                ViewBag.Categories = values;
                return View();
            }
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
            return View(model);
        }

        [HttpGet]
        public async Task<ActionResult> UpdateBook(int id)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var responseMessage = await client.GetAsync($"Book/{id}");
            var categoryResponse = await client.GetAsync("Category");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var categoryJsonData = await categoryResponse.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<UpdateBookViewModel>(jsonData);
                var categoryValue = JsonConvert.DeserializeObject<List<CategoryViewModel>>(categoryJsonData);
                ViewBag.Categories = categoryValue;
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
