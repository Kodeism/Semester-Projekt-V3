using Maleren.Domain.Entities;

namespace Maleren.Domain.DiscountStrategy
{
    public abstract class LoyaltyDiscount : IDiscountStrategy
    {
        private decimal MinKr;
        private int MinMonth;
        private int MinOrder;
        private decimal Discount;
        private DateTime DateNow = DateTime.Today;
        private CustomerCategory CustomerCategory;
        private string DiscountType;
        public LoyaltyDiscount(CustomerCategory customerCategory, string discountType)
        {
            CustomerCategory = customerCategory;
            Discount = DiscountSettings.Discounts[CustomerCategory][0];
            MinKr = DiscountSettings.Discounts[CustomerCategory][1];
            MinMonth = (int)DiscountSettings.Discounts[CustomerCategory][2];
            MinOrder = (int)DiscountSettings.Discounts[CustomerCategory][3];
            DiscountType = discountType;
        }

        CalculateDiscountResult IDiscountStrategy.GetDiscount(Order order)
        {
            if (order.Customer.History.Where(Order => Order.Dato >= DateNow.AddMonths(-MinMonth) && Order.Total >= MinKr).Count() >= MinOrder && order.Customer.CustomerCategory == CustomerCategory)
            {
                return new CalculateDiscountResult(true, order.Total * Discount, DiscountType);
            }
            return new CalculateDiscountResult(false, 0, DiscountType);
        }
    }
}
