using Microsoft.Extensions.Diagnostics.HealthChecks;
using MinecraftSkins.Services.Interfaces;

namespace MinecraftSkins.Api.Health
{
    public class BtcRateHealthCheck
    {
        private readonly IBtcRateService _btcRateService;

        public BtcRateHealthCheck(IBtcRateService btcRateService)
        {
            _btcRateService = btcRateService;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var rate = await _btcRateService.GetRateAsync(cancellationToken);

                if (rate.Rate <= 0)
                    return HealthCheckResult.Unhealthy("Invalid BTC rate");

                return HealthCheckResult.Healthy("BTC provider reachable");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("BTC provider failed", ex);
            }
        }
    }
}
