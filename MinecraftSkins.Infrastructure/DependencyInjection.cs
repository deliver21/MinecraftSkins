using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MinecraftSkins.Infrastructure.Caching;
using MinecraftSkins.Infrastructure.External;
using MinecraftSkins.Infrastructure.Persistence;
using MinecraftSkins.Infrastructure.Repositories;
using MinecraftSkins.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"));
            });

            services.AddScoped<ISkinRepository, SkinRepository>();
            services.AddScoped<IPurchaseRepository, PurchaseRepository>();

            services.AddMemoryCache();

            services.AddHttpClient<CoinbaseBtcRateClient>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(5);
            });

            services.AddScoped<IBtcRateService, BtcRateCacheService>();

            return services;

        }
    }
}
