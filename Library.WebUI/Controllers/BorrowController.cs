using Library.WebUI.Models.Books;
using Library.WebUI.Models.Common;
using Library.WebUI.Models.Borrows;
using Library.WebUI.Models.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace Library.WebUI.Controllers
{
    [Authorize(Roles ="Admin")]
    public class BorrowController : Controller
    {

        private readonly IHttpClientFactory _httpClientFactory;

        public BorrowController(IHttpClientFactory httpClientFactory) { _httpClientFactory = httpClientFactory; }

        private async Task LoadDropdownsAsync()
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var memberResponse = await client.GetAsync("Member");
            if (memberResponse.IsSuccessStatusCode)
            {
                var memberJson = await memberResponse.Content.ReadAsStringAsync();
                ViewBag.Members = JsonConvert.DeserializeObject<List<MemberViewModel>>(memberJson);
            }
            else ViewBag.Members = new List<MemberViewModel>();
            var bookResponse = await client.GetAsync("Book?pageSize=1000");
            if (bookResponse.IsSuccessStatusCode)
            {
                var bookJson = await bookResponse.Content.ReadAsStringAsync();
                var pagedBooks = JsonConvert.DeserializeObject<PagedResultViewModel<BookViewModel>>(bookJson);
                ViewBag.Books = pagedBooks?.Items ?? new List<BookViewModel>();
            }
            else ViewBag.Books = new List<BookViewModel>();
        }

        public async Task<ActionResult> Index()
        {
            var client =  _httpClientFactory.CreateClient("LibraryApi");
            var responseMessage = await client.GetAsync("Borrow");
            if (responseMessage.IsSuccessStatusCode) 
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<BorrowViewModel>>(jsonData);
                return View(values);
            }
             return View(new List<BorrowViewModel>());
        }
        [HttpGet]
        public async Task<ActionResult> AddBorrow() 
        {
            await LoadDropdownsAsync();
            return View();


        }

        [HttpPost] 
        public async Task<ActionResult> AddBorrow(AddBorrowViewModel addBorrowViewModel)
        {
            var client =  _httpClientFactory.CreateClient("LibraryApi");
            var jsonData = JsonConvert.SerializeObject(addBorrowViewModel);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("Borrow",content);


            if (responseMessage.IsSuccessStatusCode) 
            {
                return RedirectToAction("Index");
            }
            await LoadDropdownsAsync();
            var hataMesaji = await responseMessage.Content.ReadAsStringAsync();
            ModelState.AddModelError("", hataMesaji);
            return View(addBorrowViewModel);
            
           

        }


        public async Task<ActionResult> ReturnBook(int id) 
        { 
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var responseMessage = await client.PutAsync($"Borrow/Return/{id}", null);
            if (!responseMessage.IsSuccessStatusCode)
            {
                TempData["Hata"] = await responseMessage.Content.ReadAsStringAsync();
            }
            return RedirectToAction("Index");
        }

    }
}
