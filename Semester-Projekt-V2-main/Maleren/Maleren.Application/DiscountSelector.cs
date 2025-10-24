using Maleren.Domain.Entities;

namespace Maleren.Application
{
    public class DiscountSelector
    {
        private readonly Order _order;
        public DiscountSelector(Order order)
        {
            _order = order;
        }

        public void FindBestDiscount()
        { }
    }
}
