using Maleren.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maleren.Domain.DiscountStrategy
{
    public static class DiscountSettings
    {
        public static readonly Dictionary<CustomerCategory, List<decimal>> Discounts = new()
        {
            { CustomerCategory.Private, new List<decimal>(){ 0.05m/*discount*/, 1000/*minkr*/, 2/*minMonth*/, 2/*minOrder*/}},
            { CustomerCategory.Company, new List<decimal>(){ 0.07m/*discount*/, 1000/*minkr*/, 2/*minMonth*/, 2/*minOrder*/}},
            { CustomerCategory.NonProfit, new List<decimal>(){ 0.10m }}
        };
    }
}