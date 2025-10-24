using Maleren.Application.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maleren.Application.Objects
{
    public class PriceFilter
    {
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public OrderBy? OrderBy { get; set; }
        public bool? Ascending { get; set; }
    }
}
