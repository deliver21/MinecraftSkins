using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinecraftSkins.Infrastructure.Caching;
using MinecraftSkins.Services.Interfaces;

namespace MinecraftSkins.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RatesController : ControllerBase
    {
        private readonly IBtcRateService _rateService;

        public RatesController(IBtcRateService rateService)
        {
            _rateService = rateService;
        }

        [HttpGet("btc-usd")]
        public async Task<IActionResult> Get(CancellationToken ct)
        {
            var rate = await _rateService.GetRateAsync(ct);

            return Ok(rate);
        }
    }
}
