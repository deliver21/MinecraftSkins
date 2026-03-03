using MinecraftSkins.Domain.Enums;
using MinecraftSkins.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MinecraftSkins.Domain.Entities
{
    public class Purchase
    {
        public Guid Id { get; private set; }
        public Guid SkinId { get; private set; }

        public decimal PriceUsdFinal { get; private set; }
        public decimal BtcUsdRate { get; private set; }

        public string BuyerId { get; private set; } = default!;
        public DateTime PurchasedAtUtc { get; private set; }

        public string ExternalRateSource { get; private set; } = default!;

        private Purchase() { }

        public Purchase(
            Guid skinId,
            decimal price,
            decimal btcRate,
            string buyerId,
            string rateSource)
        {
            Id = Guid.NewGuid();
            SkinId = skinId;
            BuyerId = buyerId;
            PriceUsdFinal = price;
            BtcUsdRate = btcRate;
            ExternalRateSource = rateSource;
            PurchasedAtUtc = DateTime.UtcNow;
        }
    }
}
