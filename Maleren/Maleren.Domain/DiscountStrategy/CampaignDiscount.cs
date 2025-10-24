using Maleren.Domain.Entities;

namespace Maleren.Domain.DiscountStrategy
{
    public class CampaignDiscount : IDiscountStrategy
    //Kampagne rabatter er tidsbegrænsede rabatter med varegruppe, start dato, slut dato og rabat procent.
    //F.eks. 10 liter maling til udendørstræværk fra d. 12 april til og med d. 19 april, 20% rabat.
    //Vare med kampagne rabat indgår ikke i andre rabatter (f.eks. ordre rabat )
    {
        private decimal _total = 0;
        private bool CampaignCheck = false;
        CalculateDiscountResult IDiscountStrategy.GetDiscount(Order order)
        {
            foreach (OrderProduct p in order.Products)
            {
                if (p.Product.Campaign != null)
                {
                    _total += p.Total * p.Product.Campaign.Discount;
                    CampaignCheck = true;
                }
            }

            if (CampaignCheck)
            {
                return new CalculateDiscountResult(true, _total, "CampaignDiscount");
            }
            return new CalculateDiscountResult(false, _total, "CampaignDiscount");
        }
    }
}
