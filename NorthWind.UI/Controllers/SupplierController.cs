using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NorthWind.UI.Models;
using NorthWind.UI.Models.DTO;
using System.Net.Http.Headers;
using System.Text;

namespace NorthWind.UI.Controllers
{
    public class SupplierController : Controller
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _accessor;
        private readonly string _baseUrl = "http://localhost:5155/api/Supplier";

        public SupplierController(IHttpClientFactory factory, IHttpContextAccessor accessor)
        {
            _client = factory.CreateClient();
            _accessor = accessor;
        }

        private void AddAuth()
        {
            var token = _accessor.HttpContext?.Session.GetString("JWToken");
            if (!string.IsNullOrEmpty(token))
                _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<IActionResult> Index()
        {
            AddAuth();
            var res = await _client.GetAsync(_baseUrl);
            if (!res.IsSuccessStatusCode) return View(new List<SupplierDto>());
            var json = await res.Content.ReadAsStringAsync();
            var data = JsonConvert.DeserializeObject<List<SupplierDto>>(json);
            return View(data);
        }
        public async Task<IActionResult> Edit(int id)
        {
            AddAuth();
            var response = await _client.GetAsync($"{_baseUrl}/{id}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();
            var supplier = JsonConvert.DeserializeObject<SupplierDto>(json);
            return View(supplier);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(SupplierDto model)
        {
            AddAuth();
            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PutAsync($"{_baseUrl}/{model.Id}", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Update failed";
                return View(model); // Return the model with error message
            }

            return RedirectToAction(nameof(Index)); // Redirect to Index after successful update
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(SupplierDto model)
        {
            AddAuth();
            var json = JsonConvert.SerializeObject(model);
            var res = await _client.PostAsync(_baseUrl, new StringContent(json, Encoding.UTF8, "application/json"));
            if (!res.IsSuccessStatusCode) { ViewBag.Error = "Create failed"; return View(model); }
            return RedirectToAction(nameof(Index));
        }
    }
}
