using Library.WebUI.Models.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace Library.WebUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MemberController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public MemberController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<ActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var responseMessage = await client.GetAsync("Member");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<MemberViewModel>>(jsonData);
                return View(values);
            }
            return View(new List<MemberViewModel>());
        }

        [HttpGet]
        public ActionResult AddMember() => View();

        [HttpPost]
        public async Task<ActionResult> AddMember(AddMemberViewModel model)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var jsonData = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("Member", content);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<ActionResult> UpdateMember(int id)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var responseMessage = await client.GetAsync($"Member/{id}");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<UpdateMemberViewModel>(jsonData);
                return View(value);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<ActionResult> UpdateMember(UpdateMemberViewModel model)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            var jsonData = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("Member", content);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public async Task<ActionResult> DeleteMember(int id)
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            await client.DeleteAsync($"Member/{id}");
            return RedirectToAction("Index");
        }
    }
}
