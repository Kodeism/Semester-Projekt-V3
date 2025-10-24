using Maleren.Application.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Maleren.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Maleren.Application.Filters;

namespace Maleren.Infrastructor.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _db.Products.FirstOrDefaultAsync(p=>p.Id==id);
        }
        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _db.Products.ToListAsync();
        }
        public async Task AddAsync(Product product)
        {
            await _db.Products.AddAsync(product);
            await _db.SaveChangesAsync();
        }
        public async Task UpdateAsync(Product product)
        {
            _db.Products.Update(product);
            await _db.SaveChangesAsync();
        }
        public async Task DeleteAsync(Product product)
        {
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
        }
        public async Task<IEnumerable<Product>> GetByFilterAsync(ProductFilter productFilter)
        {
            var query = _db.Products.AsQueryable();
            if (!string.IsNullOrEmpty(productFilter.NameContains))
            {
                query = query.Where(p => p.Name.Contains(productFilter.NameContains));
            }
            if (productFilter.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= productFilter.MinPrice.Value);
            }
            if (productFilter.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= productFilter.MaxPrice.Value);
            }
            if(productFilter.InStock.HasValue)
            {
                query = query.Where(p => p.InStock == productFilter.InStock.Value);
            }
            if(productFilter.OnDiscount.HasValue)
            {
                query = query.Where(p => p.Campaign.IsActive == productFilter.OnDiscount);
            }
            return await query.ToListAsync();
        }

    }
}
