using Maleren.Domain.Entities;

namespace Maleren.Domain.DiscountStrategy
{
    public interface IDiscountStrategy
    {
        //For at kunne udregne disse skal 
        double GetDiscount(Order order);
    }
    public class CampaignDiscount : IDiscountStrategy
    //Kampagne rabatter er tidsbegrænsede rabatter med varegruppe, start dato, slut dato og rabat procent.
    //F.eks. 10 liter maling til udendørstræværk fra d. 12 april til og med d. 19 april, 20% rabat.
    //Vare med kampagne rabat indgår ikke i andre rabatter (f.eks. ordre rabat )
    {
        private decimal _total;
        public double GetDiscount(Order order)
        {
            return 0;
        }
    }

    public class LoyaltyDiscount : IDiscountStrategy
    //B2C
    //Ved mere en x bestillinger af mindst y kr.indenfor de sidste z måneder, t % ordre rabat
    {
        public double GetDiscount(Order order)
        { return -1; }
    }

    public class CustomerCategoryDiscount : IDiscountStrategy
    //B2B kunder kan oprettes flere rabatkategorier - disse kan både være som på varekategorier rabat eller som ordre rabat
    //- f.eks. Rabatkategori A, ordrerabat x % eller Rabatkategori S, Varegruppe Z, varerabat x %
    {
        public double GetDiscount(Order order)
        { return -1; }
    }

    public class TurnoverDiscount : IDiscountStrategy
    //B2B kunder kan tilknyttes en omsætningsrabat.
    //Ved mere en x bestillinger af mindst y kr. indenfor de sidste z måneder, t % ordre rabat
    {
        public double GetDiscount(Order order)
        { return -1; }
    }
    public class OrganizationPriceCalc : PriceCalcservice
    {
        public override decimal GetDiscount(Decimal Total)
        {
            decimal discount = Total switch
            {
               >= 100000 => Total * 0.30m,
               >= 75000 => Total * 0.25m,
               >= 50000 => Total * 0.20m,
               >= 10000 => Total * 0.15m,
                _ => 0
            };
            return discount;
        }
    }

    public class IndividualPriceCalc : PriceCalcservice
    {
        public override decimal GetDiscount(Decimal Total)
        {
            decimal discount = Total switch
            {
                >= 10000 => Total * 0.20m,
                >= 5000 => Total * 0.15m,
                >= 1000 => Total * 0.10m,
                _ => 0
            };
            return discount;
        }
    }
    public class NonProfitPriceCalc : PriceCalcservice
    {
        public override decimal GetDiscount(Decimal Total)
        {
            return Total * 0.20m;
        }
    }
}
