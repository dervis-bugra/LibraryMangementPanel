using Library.WebUI.Models.NewsletterSubscribers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace Library.WebUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class NewsletterSubscriberController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public NewsletterSubscriberController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<ActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var responseMessage = await client.GetAsync("NewsletterSubscriber");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<NewsletterSubscriberViewModel>>(jsonData);
                return View(values);
            }
            return View(new List<NewsletterSubscriberViewModel>());
        }

        [HttpGet]
        public ActionResult AddNewsletterSubscriber() => View();

        [HttpPost]
        public async Task<ActionResult> AddNewsletterSubscriber(AddNewsletterSubscriberViewModel model)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var jsonData = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("NewsletterSubscriber", content);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<ActionResult> UpdateNewsletterSubscriber(int id)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var responseMessage = await client.GetAsync($"NewsletterSubscriber/{id}");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<UpdateNewsletterSubscriberViewModel>(jsonData);
                return View(value);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<ActionResult> UpdateNewsletterSubscriber(UpdateNewsletterSubscriberViewModel model)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var jsonData = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("NewsletterSubscriber", content);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public async Task<ActionResult> DeleteNewsletterSubscriber(int id)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            await client.DeleteAsync($"NewsletterSubscriber/{id}");
            return RedirectToAction("Index");
        }
    }
}
