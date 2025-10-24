using Maleren.Application.Objects;
using Maleren.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maleren.Application.Filters
{
    public class OrderFilter : PriceFilter
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public bool? Pending { get; set; }
        public string? CustomerNameContains { get; set; }
        public OrderProduct? OrderContainsProduct { get; set; }
        public CustomerCategory? CustomerType { get; set; }
    }
}
