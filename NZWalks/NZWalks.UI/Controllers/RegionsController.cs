using Microsoft.AspNetCore.Mvc;
using NZWalks.UI.Models;
using NZWalks.UI.Models.DTO;
using System.Net.Http.Json;

namespace NZWalks.UI.Controllers
{
    public class RegionsController : Controller
    {
        private readonly IHttpClientFactory httpClientFactory;
        private readonly string apiBaseUrl;

        public RegionsController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            this.httpClientFactory = httpClientFactory;
            apiBaseUrl = configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7070/";
        }

        private HttpClient CreateApiClient()
        {
            var client = httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(apiBaseUrl);
            return client;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = CreateApiClient();
                var regions = await client.GetFromJsonAsync<List<RegionDto>>("api/regions");
                return View(regions ?? new List<RegionDto>());
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not connect to the NZWalks API. Please check that the API is running.");
                return View(new List<RegionDto>());
            }
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(AddRegionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var client = CreateApiClient();
                var response = await client.PostAsJsonAsync("api/regions", model);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "The region could not be added. Check your access and the submitted details.");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not connect to the NZWalks API.");
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            if (id == Guid.Empty)
            {
                return NotFound();
            }

            try
            {
                var client = CreateApiClient();
                var region = await client.GetFromJsonAsync<RegionDto>($"api/regions/{id}");

                return region == null ? NotFound() : View(region);
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Could not connect to the NZWalks API.");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RegionDto request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            try
            {
                var client = CreateApiClient();
                var response = await client.PutAsJsonAsync($"api/regions/{request.Id}", request);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Edit), new { id = request.Id });
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                ModelState.AddModelError(string.Empty, "The region could not be updated. Check your access and the submitted details.");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not connect to the NZWalks API.");
            }

            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(RegionDto request)
        {
            try
            {
                var client = CreateApiClient();
                var response = await client.DeleteAsync($"api/regions/{request.Id}");

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                return StatusCode((int)response.StatusCode, "The region could not be deleted.");
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Could not connect to the NZWalks API.");
            }
        }
    }
}