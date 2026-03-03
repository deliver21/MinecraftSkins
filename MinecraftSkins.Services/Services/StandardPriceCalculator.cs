using MinecraftSkins.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Services.Services
{
    public class StandardPriceCalculator : IPriceCalculator
    {
        public decimal Calculate(decimal basePriceUsd, decimal btcUsdRate)
        {
            var multiplier = 1m + (btcUsdRate / 100000m);

            if (multiplier > 3m)
                multiplier = 3m;

            var final = basePriceUsd * multiplier;

            return Math.Round(final, 2, MidpointRounding.ToEven);
        }
    }
}
