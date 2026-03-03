using Microsoft.AspNetCore.Mvc;
using MinecraftSkins.Web.Models.Dtos;

namespace MinecraftSkins.Web.Controllers
{
    public class PurchaseController : Controller
    {
        private readonly IHttpClientFactory _factory;

        public PurchaseController(IHttpClientFactory factory)
        {
            _factory = factory;
        }

        [HttpGet]
        public IActionResult Index(Guid skinId)
        {
            var model = new PurchaseRequestDto
            {
                SkinId = skinId
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(PurchaseRequestDto model)
        {
            var client = _factory.CreateClient("ApiClient");

            var response = await client.PostAsJsonAsync("api/Purchases", model);

            if (response.IsSuccessStatusCode)
                ViewBag.Message = "Purchase successful!";
            else
                ViewBag.Message = "Purchase failed.";

            return View(model);
        }
    }
}
