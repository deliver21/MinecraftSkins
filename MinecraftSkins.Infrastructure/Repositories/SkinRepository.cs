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
    public class SkinRepository : ISkinRepository
    {
        private readonly AppDbContext _db;
        public SkinRepository(AppDbContext db) 
        { 
            _db = db;
        }
        public async Task AddAsync(Skin skin, CancellationToken ct)
        {
            await _db.Skins.AddAsync(skin, ct);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Skin skin, CancellationToken ct)
        {
            skin.SoftDelete();
            await _db.SaveChangesAsync(ct);
        }

        public async Task<List<Skin>> GetAsync(bool availableOnly, string? search, int skip, int take, CancellationToken ct)
        {
            var query = _db.Skins.AsNoTracking().AsQueryable();

            if(availableOnly)
                query = query.Where(x => x.IsAvailable);

            if(!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.Name.Contains(search));
            }

            return await query.OrderBy(x => x.Name).Skip(skip).Take(take).ToListAsync(ct);
        }

        public async Task<Skin?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            return await _db.Skins.FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task UpdateAsync(Skin skin, CancellationToken ct)
        {
            _db.Skins.Update(skin);
            await _db.SaveChangesAsync(ct);
        }
    }
}
