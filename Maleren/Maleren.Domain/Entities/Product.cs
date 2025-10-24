using System.ComponentModel.DataAnnotations;

namespace Maleren.Domain.Entities
{
    public class Product : EntityBase
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Tags { get; set; } = string.Empty;
        public Campaign Campaign { get; set; }
        public int CampaignId { get; set; }
        public bool InStock { get; set; }
        public ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
        public Product()
        {

        }

    }
}
