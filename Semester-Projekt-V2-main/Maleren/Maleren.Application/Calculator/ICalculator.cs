using Maleren.Domain.DiscountStrategy;
using Maleren.Domain.Entities;

namespace Maleren.Application.Calculator;

public interface ICalculator
{
    public double Calculate(List<Product> products, IDiscountStrategy strategy);
}