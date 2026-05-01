using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using websiteProject.Models;

namespace websiteProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "admin")]
    public class Employee_RequestController : Controller
    {
        private readonly HttpClient _httpClient;

        public Employee_RequestController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7011/");
        }

        private void AddJwtToken_Header()
        {
            var token = HttpContext.Session.GetString("Jwt");

            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            AddJwtToken_Header();

            var response = await _httpClient.GetAsync("api/home");

            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    return RedirectToAction("Login", "User", new { area = "" });

                return View(new List<EmployeeVM>());
            }

            var json = await response.Content.ReadAsStringAsync();

            var data = JsonSerializer.Deserialize<List<EmployeeVM>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(data ?? new List<EmployeeVM>());
        }

        // GET CREATE
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST CREATE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            AddJwtToken_Header();

            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/home", content);
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    return RedirectToAction("Login", "User", new { area = "" });

                ModelState.AddModelError("", result);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // DELETE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            AddJwtToken_Header();

            await _httpClient.DeleteAsync($"api/home/{id}");

            return RedirectToAction(nameof(Index));
        }

        // GET EDIT
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            AddJwtToken_Header();

            var response = await _httpClient.GetAsync($"api/home/{id}");

            if (!response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            var data = await response.Content.ReadFromJsonAsync<EmployeeVM>();

            return View(data);
        }

        // POST EDIT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            AddJwtToken_Header();

            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"api/home/{id}", content);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Failed to update employee.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}