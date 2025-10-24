using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maleren.Domain.Entities
{
    public class OrderProduct : EntityBase
    {
        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int Quantity { get; set; }
        public decimal Total { get; set; }
        public decimal PriceAtPurchase { get; set; }

        public OrderProduct() { }
        public OrderProduct(Product product, int quantity)
        {
            ProductId = product.Id;
            Quantity = quantity;
            PriceAtPurchase = product.Price;
            Total = (PriceAtPurchase * quantity);
        }
    }
}
