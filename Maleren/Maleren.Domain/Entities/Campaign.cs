namespace Maleren.Domain.Entities;

public class Campaign : EntityBase
{
    public bool IsActive { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public decimal Discount { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public Campaign()
    {
    }
}