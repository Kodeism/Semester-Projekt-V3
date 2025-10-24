namespace Maleren.Domain.Entities
{
    public class Customer : EntityBase

    {
        public string Name { get; set; } = null!;
        public List<Order> History = new List<Order>();
        public CustomerCategory CustomerCategory { get; set; }
        public void AddOrder(Order order)
        {
            History.Add(order);
        }
        public void RemoveOrder(Order order)
        {             
            History.Remove(order);
        }
    }
}   