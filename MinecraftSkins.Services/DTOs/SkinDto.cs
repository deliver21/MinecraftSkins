using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Services.DTOs
{
    public class SkinDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public decimal BasePriceUsd { get; set; }
        public bool IsAvailable { get; set; }

        public decimal FinalPriceUsd { get; set; }
    }
}
