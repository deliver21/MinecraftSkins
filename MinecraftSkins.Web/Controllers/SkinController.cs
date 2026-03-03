using Microsoft.AspNetCore.Mvc;
using MinecraftSkins.Web.Models.Dtos;

namespace MinecraftSkins.Web.Controllers
{
    public class SkinController : Controller
    {
        private readonly IHttpClientFactory _factory;

        public SkinController(IHttpClientFactory factory)
        {
            _factory = factory;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSkinDto model)
        {
            var client = _factory.CreateClient("ApiClient");

            var response = await client.PostAsJsonAsync("api/Skins", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index", "Home");

            ModelState.AddModelError("", "Failed to create skin.");
            return View(model);
        }
    }
}
