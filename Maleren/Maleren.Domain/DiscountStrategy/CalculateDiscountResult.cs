namespace Maleren.Domain.DiscountStrategy;

public record CalculateDiscountResult(bool activeDiscountStrategy, decimal discount, string strategy);