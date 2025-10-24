using Maleren.Domain.Entities;

namespace Maleren.Domain.DiscountStrategy;

public class NonProfitDiscount : IDiscountStrategy
{
    CalculateDiscountResult IDiscountStrategy.GetDiscount(Order order)
    {
        if (order.Customer.CustomerCategory == CustomerCategory.NonProfit)
        {
            return new CalculateDiscountResult(true, order.Total * DiscountSettings.Discounts[order.Customer.CustomerCategory][0], "NonProfitDiscount");
        }
        return new CalculateDiscountResult(false, 0, "NonProfitDiscount");
    }
}