using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Services.DTOs
{
    public class PurchaseDto
    {
        public Guid Id { get; set; }
        public Guid SkinId {  get; set; }
        public decimal FinalPriceUsd {  get; set; }
        public decimal BtcUsdRate {  get; set; }

        public DateTime PurchasedAtUtc {  get; set; }
    }
}
