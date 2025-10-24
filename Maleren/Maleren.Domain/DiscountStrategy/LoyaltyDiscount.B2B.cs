using Maleren.Domain.Entities;

namespace Maleren.Domain.DiscountStrategy
{
    public class LoyaltyDiscount_B2B : LoyaltyDiscount
    //B2B kunder kan tilknyttes en omsætningsrabat.
    //Ved mere en x bestillinger af mindst y kr.indenfor de sidste z måneder, t % ordre rabat
    {
        public LoyaltyDiscount_B2B() : base(CustomerCategory.Company, "LoyaltyDiscount_B2B")
        {
        }
    }
}
