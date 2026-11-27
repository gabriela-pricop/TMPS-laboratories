using Lab4.Domain.Models;

namespace Lab4.Patterns.Strategy;

public interface IPricingStrategy
{
    string Name { get; }

    decimal PriceOf(IBakedItem item);
}