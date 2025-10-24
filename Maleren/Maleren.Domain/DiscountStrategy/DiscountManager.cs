using Maleren.Domain.Entities;
using System.Threading.Tasks;

namespace Maleren.Domain.DiscountStrategy;

public class DiscountManager : IDiscountStrategy
{
    private readonly List<IDiscountStrategy> DiscountStrategies;
    public DiscountManager()
    {
        DiscountStrategies = new List<IDiscountStrategy>()
        {
            new LoyaltyDiscount_B2B(),
            new LoyaltyDiscount_B2C(),
            new CampaignDiscount(),
            new NonProfitDiscount()
        };
    }
    public CalculateDiscountResult GetDiscount(Order order)
    {
        CalculateDiscountResult bestDiscountResult = new CalculateDiscountResult(false, 0, "");
        var tasks = new List<Task<CalculateDiscountResult>>();
        foreach (var DiscountStrategy in DiscountStrategies)
        {
            tasks.Add(Task.Run(() =>
            {
               return DiscountStrategy.GetDiscount(order);
            }));
        }
        Task.WaitAll(tasks);
        bestDiscountResult = tasks.Where(task => task.Result.activeDiscountStrategy).Select(task => task.Result).MaxBy(discount => discount.discount) ?? bestDiscountResult;
        return bestDiscountResult;
    }
}