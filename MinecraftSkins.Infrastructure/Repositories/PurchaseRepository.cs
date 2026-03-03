using Microsoft.EntityFrameworkCore;
using MinecraftSkins.Domain.Entities;
using MinecraftSkins.Infrastructure.Persistence;
using MinecraftSkins.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Infrastructure.Repositories
{
    public class PurchaseRepository : IPurchaseRepository
    {
        private readonly AppDbContext _db;
        public PurchaseRepository(AppDbContext db) 
        { 
            _db = db;
        }

        public async Task AddAsync(Purchase purchase, CancellationToken ct)
        {
            await _db.Purchases.AddAsync(purchase, ct);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<Purchase?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            return await _db.Purchases.FirstOrDefaultAsync(u => u.Id == id, ct);
        }

        public async Task<List<Purchase>> GetAsync(string? buyerId, Guid skinId, DateTime from, DateTime to, int skip, int take, CancellationToken ct)
        {
            var query = _db.Purchases.AsNoTracking().AsQueryable();

            if(!string.IsNullOrEmpty(buyerId))            
                query = query.Where(u => u.BuyerId == buyerId);

            if(skinId != Guid.Empty)
                query = query.Where(u => u.SkinId == skinId);

            if(from != DateTime.MinValue)            
                query = query.Where(u => u.PurchasedAtUtc >= from);

            if(to != DateTime.MinValue)
                query = query.Where(u => u.PurchasedAtUtc <= to);       

            return await query.OrderByDescending(u => u.PurchasedAtUtc).Skip(skip).Take(take).ToListAsync(ct);
        }       
    }
}
