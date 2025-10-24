using Maleren.Domain.DiscountStrategy;
using Maleren.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MalerenTest.DiscountManagerTest.LoyalityDiscounts
{
    public class B2BTests : LoyaltyDiscountTests
    {
        protected override Customer GetCustomer()
        {
            return new Customer()
            {
                CustomerCategory = CustomerCategory.Company,
                Name = "TestKunde",
            };
        }
        protected override decimal GetDiscountAmount()
        {
            return DiscountSettings.Discounts[CustomerCategory.Company][0];
        }
        protected override decimal GetValidOrderTotal()
        {
            return 1000;
        }
        protected override decimal GetInvalidOrderTotal()
        {
            return 999;
        }
        protected override DateTime GetValidOrderDate()
        {
            return DateTime.Now.AddMonths(-1);
        }
        protected override DateTime GetInvalidOrderDate()
        {
            return DateTime.Now.AddMonths(-3);
        }
    }
}
