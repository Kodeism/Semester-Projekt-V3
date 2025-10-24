using Maleren.Application.Calculator;
using Maleren.Domain.DiscountStrategy;
using Maleren.Domain.Entities;

namespace Maleren.Infrastructor.CalculateOrder;

public class CalculateOrderDiscount : ICalculateOrder
{
    private IDiscountStrategy DiscountManager;
    public CalculateOrderDiscount(IDiscountStrategy discountManager)
    {
        DiscountManager = discountManager;
    }
    decimal ICalculateOrder.Calculate(Order order)
    {
        return order.Total - DiscountManager.GetDiscount(order).discount;
    }
}