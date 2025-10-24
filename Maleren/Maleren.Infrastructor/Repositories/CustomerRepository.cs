using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Maleren.Application.RepositoryInterfaces;
using Maleren.Application.Filters;
using Maleren.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Maleren.Infrastructor.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _db;
        public CustomerRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _db.Customers.Where(o=>o.Id == id).FirstOrDefaultAsync();
        }
        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _db.Customers.ToListAsync();
        }
        public async Task AddAsync(Customer customer)
        {
            await _db.Customers.AddAsync(customer);
            await _db.SaveChangesAsync();
        }
        public async Task UpdateAsync(Customer customer)
        {
            _db.Customers.Update(customer);
            await _db.SaveChangesAsync();
        }
        public async Task DeleteAsync(Customer customer)
        {
            _db.Customers.Remove(customer);
            await _db.SaveChangesAsync();
        }
        public async Task<IEnumerable<Customer>> GetByFilterAsync(CustomerFilter customerFilter)
        {
            var query = _db.Customers.AsQueryable();
            if (!string.IsNullOrEmpty(customerFilter.NameContains))
            {
                query = query.Where(c => c.Name.Contains(customerFilter.NameContains));
            }
            if (customerFilter.Category.HasValue)
            {
                query = query.Where(c => c.CustomerCategory==customerFilter.Category);
            }
            if (customerFilter.MinOrders.HasValue)
            {
                query = query.Where(c => c.History.Count >= customerFilter.MinOrders);
            }
            if (customerFilter.MaxOrders.HasValue)
            {
                query = query.Where(c => c.History.Count <= customerFilter.MaxOrders);
            }
            return await query.ToListAsync();
        }
    }
}
