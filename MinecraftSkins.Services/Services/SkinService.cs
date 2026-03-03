using MinecraftSkins.Services.DTOs;
using MinecraftSkins.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Services.Services
{
    public class SkinService
    {
        private readonly ISkinRepository _skinRepository;
        private readonly IBtcRateService _rateService;
        private readonly IPriceCalculator _priceCalculator;

        public SkinService(
            ISkinRepository skinRepository,
            IBtcRateService rateService,
            IPriceCalculator priceCalculator)
        {
            _skinRepository = skinRepository;
            _rateService = rateService;
            _priceCalculator = priceCalculator;
        }

        public async Task<List<SkinDto>> GetAsync(
        bool availableOnly,
        string? search,
        int skip,
        int take,
        CancellationToken ct)
        {
            var skins = await _skinRepository.GetAsync(
                availableOnly,
                search,
                skip,
                take,
                ct);

            var rate = await _rateService.GetRateAsync(ct);

            return skins.Select(s => new SkinDto
            {
                Id = s.Id,
                Name = s.Name,
                BasePriceUsd = s.BasePriceUsd,
                IsAvailable = s.IsAvailable,
                FinalPriceUsd = _priceCalculator.Calculate(
                    s.BasePriceUsd,
                    rate.Rate)
            }).ToList();
        }

    }
}
