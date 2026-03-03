namespace MinecraftSkins.Web.Models.Dtos
{
    public class SkinDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
    }
}
