using Microsoft.EntityFrameworkCore;
using MinecraftSkins.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<Skin> Skins => Set<Skin>();
        public DbSet<Purchase> Purchases => Set<Purchase>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            builder.Entity<Skin>()
                .HasQueryFilter(s => !s.IsDeleted);

            builder.Entity<Skin>()
                .Property<byte[]>("RowVersion")
                .IsRowVersion();

        }
    }
}
