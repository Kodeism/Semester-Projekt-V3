using Maleren.Domain.Entities;

namespace Maleren.Application.Calculator;

public interface ICalculateOrder
{
    public decimal Calculate(Order order);
}