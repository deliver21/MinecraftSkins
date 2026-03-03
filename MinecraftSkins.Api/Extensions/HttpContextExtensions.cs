namespace MinecraftSkins.Api.Extensions
{
    public static class HttpContextExtensions
    {
        public static string GetBuyerId(this HttpContext context)
        {
            if (context.Request.Headers.TryGetValue("X-User-Id", out var value))
                throw new UnauthorizedAccessException("Missing X-User-Id header.");

            return value.ToString();
        }
    }
}
