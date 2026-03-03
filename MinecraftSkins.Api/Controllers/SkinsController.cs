using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinecraftSkins.Services.DTOs;
using MinecraftSkins.Services.Services;

namespace MinecraftSkins.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SkinsController : ControllerBase
    {
        private readonly SkinService _service;
        public SkinsController(SkinService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] bool availableOnly = false,
            [FromQuery] string? search = null,
            [FromQuery] int skip = 0,
            [FromQuery] int take = 20,
            CancellationToken ct = default)
        {
            var result = await _service.GetAsync(availableOnly, search, skip, take, ct);

            return Ok(result);
        }
    }
}
