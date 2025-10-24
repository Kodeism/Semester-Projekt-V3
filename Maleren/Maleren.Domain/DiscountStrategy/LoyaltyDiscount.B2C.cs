using Maleren.Domain.Entities;

namespace Maleren.Domain.DiscountStrategy
{
    public class LoyaltyDiscount_B2C : LoyaltyDiscount
    //B2C 
    //Ved mere en x bestillinger af mindst y kr. indenfor de sidste z måneder, t % ordre rabat
    {
        public LoyaltyDiscount_B2C() : base(CustomerCategory.Private, "LoyaltyDiscount_B2C")
        {

        }
    }
}
