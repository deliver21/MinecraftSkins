using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinecraftSkins.Api.Extensions;
using MinecraftSkins.Services.Services;

namespace MinecraftSkins.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchasesController : ControllerBase
    {
        private readonly PurchaseService _service;
        public PurchasesController(PurchaseService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Purchase(
            [FromBody] PurchaseRequest request,
            CancellationToken ct)
        {
            var buyerId = HttpContext.GetBuyerId();

            var result = await _service.PurchaseAsync(request.SkinId, buyerId, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken ct)
        {
            //Service Method Implementation
            return Ok();
        }
    }

    public class PurchaseRequest
    {
        public Guid SkinId { get; set; }
    }
}
