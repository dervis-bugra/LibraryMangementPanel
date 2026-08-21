using Library.WebUI.Models.Announcements;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace Library.WebUI.Controllers
{
    [Authorize]
    public class AnnouncementController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AnnouncementController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<ActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var responseMessage = await client.GetAsync("Announcement");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<AnnouncementViewModel>>(jsonData);
                return View(values);
            }
            return View(new List<AnnouncementViewModel>());
        }

        [HttpGet]
        public ActionResult AddAnnouncement() => View();

        [HttpPost]
        public async Task<ActionResult> AddAnnouncement(AddAnnouncementViewModel model)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var jsonData = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("Announcement", content);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<ActionResult> UpdateAnnouncement(int id)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var responseMessage = await client.GetAsync($"Announcement/{id}");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<UpdateAnnouncementViewModel>(jsonData);
                return View(value);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<ActionResult> UpdateAnnouncement(UpdateAnnouncementViewModel model)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var jsonData = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("Announcement", content);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public async Task<ActionResult> DeleteAnnouncement(int id)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            await client.DeleteAsync($"Announcement/{id}");
            return RedirectToAction("Index");
        }
    }
}
