using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MinecraftSkins.Web.Models;
using MinecraftSkins.Web.Models.Dtos;

namespace MinecraftSkins.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _factory;
        public HomeController(IHttpClientFactory factory)
        {
            _factory = factory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _factory.CreateClient("ApiClient");

            var skins = await client.GetFromJsonAsync<List<SkinDto>>("api/Skins")
                        ?? new List<SkinDto>();

            return View(skins);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
