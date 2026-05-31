using ApiUI.Dtos.TastyEventDto;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ApiUI.Controllers
{
    public class TastyEventController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TastyEventController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> TastyEventList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7029/api/TastyEvents");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultTastyEventDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult CreateTastyEvent()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateTastyEvent(UpdateTastyEventDto createTastyEventDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createTastyEventDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responsemessage = await client.PostAsync("https://localhost:7029/api/TastyEvents", stringContent);
            if (responsemessage.IsSuccessStatusCode)
            {
                return RedirectToAction("TastyEventList");
            }

            return View();
        }
        public async Task<IActionResult> DeleteTastyEvent(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync("https://localhost:7029/api/TastyEvents?id=" + id);
            return RedirectToAction("TastyEventList");

        }
        [HttpGet]
        public async Task<IActionResult> UpdateTastyEvent(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7029/api/TastyEvents/GetTastyEvent?id=1");
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<GetTastyEvenByIdtDto>(jsonData);
            return View(values);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateTastyEvent(UpdateTastyEventDto updateTastyEventDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateTastyEventDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("https://localhost:7029/api/TastyEvents/", stringContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("TastyEventList");
            }
            return View();
        }
    }
}
