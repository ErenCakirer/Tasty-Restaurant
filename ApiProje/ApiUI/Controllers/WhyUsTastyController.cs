using ApiUI.Dtos.WhyUsTastyDto;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ApiUI.Controllers
{
    public class WhyUsTastyController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public WhyUsTastyController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> WhyUsTastyList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7029/api/Services");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultTastyDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult CreateWhyUsTasty()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateWhyUsTasty(CreateTastyDto createTastyDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createTastyDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responsemessage = await client.PostAsync("https://localhost:7029/api/Services", stringContent);
            if (responsemessage.IsSuccessStatusCode)
            {
                return RedirectToAction("WhyUsTastyList");
            }

            return View();
        }
        public async Task<IActionResult> DeleteWhyUsTasty(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync("https://localhost:7029/api/Services?id=" + id);
            return RedirectToAction("WhyUsTastyList");

        }
        [HttpGet]
        public async Task<IActionResult> UpdateWhyUsTasty(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7029/api/Services/GetService?id=1");
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<GetTastyDto>(jsonData);
            return View(values);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateWhyUsTasty(UpdateTastyDto  updateTastyDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateTastyDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("https://localhost:7029/api/Services/", stringContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("WhyUsTastyList");
            }
            return View();
        }
    }
}
