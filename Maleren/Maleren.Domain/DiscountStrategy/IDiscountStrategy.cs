using Maleren.Domain.Entities;

namespace Maleren.Domain.DiscountStrategy
{
    public interface IDiscountStrategy
    {
        //For at kunne udregne disse skal 
        CalculateDiscountResult GetDiscount(Order order);
    }
}
