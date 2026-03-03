using MinecraftSkins.Domain.Entities;
using MinecraftSkins.Services.DTOs;
using MinecraftSkins.Services.Exceptions;
using MinecraftSkins.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Services.Services
{
    public class PurchaseService
    {
        private readonly ISkinRepository _skinRepository;
        private readonly IPurchaseRepository _purchaseRepository;
        private readonly IBtcRateService _rateService;
        private readonly IPriceCalculator _priceCalculator;

        public PurchaseService(ISkinRepository skinRepository, 
            IPurchaseRepository purchaseRepository, 
            IBtcRateService rateService, 
            IPriceCalculator priceCalculator)
        {
            _skinRepository = skinRepository;
            _purchaseRepository = purchaseRepository;
            _rateService = rateService;
            _priceCalculator = priceCalculator;
        }

        public async Task<PurchaseDto> PurchaseAsync(Guid skinId, string buyerId,CancellationToken ct)
        {
            var skin = await _skinRepository.GetByIdAsync(skinId, ct);

            if (skin == null)
                throw new NotFoundException("Skin is not found");

            if (!skin.IsAvailable)
                throw new ConflictException("Skin is unavailable");

            var rate = await _rateService.GetRateAsync(ct);
            var finalPrice = _priceCalculator.Calculate(skin.BasePriceUsd, rate.Rate);

            var purchase = new Purchase(
            skinId,
            finalPrice,
            rate.Rate,
            buyerId,
            rate.Source);

            await _purchaseRepository.AddAsync(purchase, ct);

            return new PurchaseDto
            {
                Id = skinId,
                SkinId = purchase.SkinId,
                FinalPriceUsd = purchase.PriceUsdFinal,
                BtcUsdRate = purchase.BtcUsdRate,
                PurchasedAtUtc = purchase.PurchasedAtUtc
            };
        }
    }
}
