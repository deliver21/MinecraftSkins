using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MinecraftSkins.Infrastructure.External
{
    public class CoinbaseBtcRateClient
    {
        private readonly HttpClient _http;
        public CoinbaseBtcRateClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<decimal> GetRateAsync(CancellationToken ct)
        {
            var response = await _http.GetAsync(
            "https://api.coinbase.com/v2/exchange-rates?currency=BTC",
            ct);

            if (!response.IsSuccessStatusCode)
                throw new Exception("External rate service failed.");

            var json = await response.Content.ReadAsStringAsync(ct);

            using var doc = JsonDocument.Parse(json);
            var rateString = doc.RootElement
                .GetProperty("data")
                .GetProperty("rates")
                .GetProperty("USD")
                .ToString();

            return decimal.Parse(rateString!, CultureInfo.InvariantCulture);
        }
    }
}
