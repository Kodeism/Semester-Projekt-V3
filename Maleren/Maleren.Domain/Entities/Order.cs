using Maleren.Domain.DiscountStrategy;

namespace Maleren.Domain.Entities
{
    public class Order : EntityBase
    {
        public decimal Total { get; set; } = 0;
        public bool Pending { get; set; }
        public DateTime Dato { get; set; } = DateTime.Now;
        public ICollection<OrderProduct> Products { get; set; } = new List<OrderProduct>();
        public Customer Customer { get; set; }
        public int CustomerId { get; set; }
        public Discount Discount { get; set; }
        public int DiscountId { get; set; }
        public Order()
        {
        }
        public void AddProduct(Product product, int quantity)
        {
            var orderProduct = new OrderProduct(product, quantity) { Order = this };
            Products.Add(orderProduct);
            CalculateOrderTotal();
        }
        public void DeleteProduct(OrderProduct orderProduct)
        {
            Products.Remove(orderProduct);
            CalculateOrderTotal();
        }
        private void CalculateOrderTotal()
        {
            Total = Products.Sum(op => op.Total);
        }
    }
}