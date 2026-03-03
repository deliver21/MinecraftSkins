using MinecraftSkins.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MinecraftSkins.Domain.Exceptions;

namespace MinecraftSkins.Domain.ValueObjects
{
    public sealed class Money
    {
        public decimal Amount { get; }

        public Money(decimal amount)
        {
            if (amount <= 0)
                throw new DomainException("Money must be positive.");

            Amount = amount;
        }

        public static Money From(decimal amount)
            => new Money(amount);
    }
}



