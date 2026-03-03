using MinecraftSkins.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Services.Interfaces
{
    public interface ISkinRepository
    {
        Task<Skin?> GetByIdAsync(Guid id,CancellationToken ct);

        Task<List<Skin>> GetAsync(bool availableOnly,
            string? search,
            int skip,
            int take,
            CancellationToken ct);

        Task AddAsync(Skin skin, CancellationToken ct);

        Task UpdateAsync(Skin skin, CancellationToken ct);

        Task DeleteAsync(Skin skin, CancellationToken ct);

    }
}
