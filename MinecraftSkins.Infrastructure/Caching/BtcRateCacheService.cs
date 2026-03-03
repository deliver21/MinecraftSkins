using Microsoft.Extensions.Caching.Memory;
using MinecraftSkins.Infrastructure.External;
using MinecraftSkins.Services.DTOs;
using MinecraftSkins.Services.Exceptions;
using MinecraftSkins.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Infrastructure.Caching
{
    public class BtcRateCacheService : IBtcRateService
    {
        private readonly IMemoryCache _cache;
        private readonly CoinbaseBtcRateClient _client;

        private const string CacheKey = "btc_usd_rate";

        public BtcRateCacheService(IMemoryCache cache, CoinbaseBtcRateClient client)
        {
            _cache = cache;
            _client = client;
        }

        public async Task<RateDto> GetRateAsync(CancellationToken ct)
        {
            if (_cache.TryGetValue(CacheKey, out RateDto cached))
            {
                return new RateDto
                {
                    Rate = cached.Rate,
                    AsOfUtc = cached.AsOfUtc,
                    Source = "Cache"
                };
            }

            try
            {
                var rate = await _client.GetRateAsync(ct);

                var dto = new RateDto
                {
                    Rate = rate,
                    AsOfUtc = DateTime.UtcNow,
                    Source = "External"
                };

                _cache.Set(CacheKey, dto, TimeSpan.FromSeconds(60));

                return dto;

            }
            catch
            {
                throw new ServiceUnavailableException("Rate service unavailable");
            }
        }
    }
}
