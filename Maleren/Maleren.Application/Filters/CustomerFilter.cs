using Maleren.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maleren.Application.Filters
{
    public class CustomerFilter
    {
        public string? NameContains { get; set; }
        public CustomerCategory? Category { get; set; }
        public int? MaxOrders { get; set; }
        public int? MinOrders { get; set; }
    }
}
