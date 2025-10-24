using Maleren.Domain.DiscountStrategy;
using Maleren.Domain.Entities;

namespace Maleren.Application.Calculator;

public class Calculator : ICalculator
{
    double ICalculator.Calculate(List<Product> products, IDiscountStrategy strategy)
    {

        return 0;
    }
}