using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Services.DTOs
{
    public class CreateSkinDto
    {
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
    }
}
