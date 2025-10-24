using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maleren.Domain.Entities
{
    public class Discount : EntityBase
    {
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public Discount()
        {
        }
    }
}
