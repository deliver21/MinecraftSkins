using MinecraftSkins.Services.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Services.Interfaces
{
    public interface IBtcRateService
    {
        Task<RateDto> GetRateAsync(CancellationToken ct);
    }
}
