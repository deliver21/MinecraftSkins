using MinecraftSkins.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Services.Interfaces
{
    public interface IPurchaseRepository
    {
        Task AddAsync(Purchase purchase, CancellationToken ct);
        Task<List<Purchase>> GetAsync(
            string? buyerId,
            Guid skinId,
            DateTime from,
            DateTime to,
            int skip,
            int take,
            CancellationToken ct);
        Task<Purchase?> GetByIdAsync(Guid id, CancellationToken ct);
    }
}
