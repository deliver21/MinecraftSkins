using MinecraftSkins.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftSkins.Domain.Entities
{
    public class Skin
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public decimal BasePriceUsd {  get; private set; }
        public bool IsAvailable { get; private set; }
        public bool IsDeleted { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }
        public DateTime UpdatedAtUtc { get; private set; }

        public Skin(string name, decimal price)
        {
            Id = Guid.NewGuid();
            Name = name;
            BasePriceUsd = price;
        }

        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice <= 0)
                throw new DomainException("Price must be greater than zero.");

            BasePriceUsd = newPrice;
            UpdatedAtUtc = DateTime.UtcNow;
        }

        public void MarkUnavailable()
        {
            IsAvailable = false;
            UpdatedAtUtc = DateTime.UtcNow;
        }

        public void SoftDelete()
        {
            IsDeleted = true;
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }
}
