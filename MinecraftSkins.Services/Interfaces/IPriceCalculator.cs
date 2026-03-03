using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Services.Interfaces
{
    public interface IPriceCalculator
    {
        decimal Calculate(decimal basePriceUsd, decimal btcUsdRate);
    }
}
