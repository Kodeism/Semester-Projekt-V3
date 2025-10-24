namespace Maleren.Domain.Entities
{
    public class Order : EntityBase
    {
        public List<Product> _products = new();
        public Order(Customer customer)
        {

        }

        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public void DeleteProduct(Product product)
        {
            _products.Remove(product);
        }

        public decimal DiscountStrategySelector()
        {
            // Lav switch cases, som opdaterer currentDiscountPrice hvis koden executes?
            decimal currentDiscountPrice;
            return 0;
        }

        public decimal CalculateOrderTotal()
        {
            return 0;
        }

    }
}