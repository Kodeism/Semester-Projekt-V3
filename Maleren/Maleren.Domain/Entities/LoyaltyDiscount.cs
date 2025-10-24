using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maleren.Domain.Entities
{
    public class LoyaltyDiscount : Discount
    {
        public decimal MinKr { get; set; }
        public int MinMonth { get; set; }
        public int MinOrder { get; set; }
        public LoyaltyDiscount() { }
    }
}
