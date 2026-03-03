using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Services.DTOs
{
    public class RateDto
    {
        public decimal Rate { get; set; }
        public DateTime AsOfUtc {  get; set; }
        public string Source { get; set; } = default!;
    }
}
