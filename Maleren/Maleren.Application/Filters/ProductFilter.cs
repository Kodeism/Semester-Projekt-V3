using Maleren.Application.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maleren.Application.Filters
{
    public class ProductFilter : PriceFilter
    {
        public string? NameContains { get; set; }
        public bool? InStock { get; set; }
        public bool? OnDiscount { get; set; }
    }
}
