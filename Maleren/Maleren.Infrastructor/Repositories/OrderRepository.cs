using Maleren.Application.RepositoryInterfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Maleren.Domain.Entities;
using Maleren.Application.Filters;

namespace Maleren.Infrastructor.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _db;
        public OrderRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _db.Orders.Include(o => o.Products).Include(o => o.Customer).FirstOrDefaultAsync(o => o.Id == id);
        }
        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _db.Orders.Include(o => o.Products).Include(o => o.Customer).ToListAsync();
        }
        public async Task AddAsync(Order order)
        {
            await _db.Orders.AddAsync(order);
            await _db.SaveChangesAsync();
        }
        public async Task UpdateAsync(Order order)
        {
            _db.Orders.Update(order);
            await _db.SaveChangesAsync();
        }
        public async Task DeleteAsync(Order order)
        {
            _db.Orders.Remove(order);
            await _db.SaveChangesAsync();
        }
        public async Task<IEnumerable<Order>> GetByFilterAsync(OrderFilter orderFilter)
        {
            var query = _db.Orders.Include(o => o.Products).Include(o => o.Customer).AsQueryable();
            if (orderFilter.Pending.HasValue)
            {
                query = query.Where(o => o.Pending == orderFilter.Pending.Value);
            }
            if (orderFilter.DateFrom.HasValue)
            {
                query = query.Where(o => o.Dato >= orderFilter.DateFrom.Value);
            }
            if (orderFilter.DateTo.HasValue)
            {
                query = query.Where(o => o.Dato <= orderFilter.DateTo.Value);
            }
            if (orderFilter.MinPrice.HasValue)
            {
                query = query.Where(o => o.Total >= orderFilter.MinPrice.Value);
            }
            if (orderFilter.MaxPrice.HasValue)
            {
                query = query.Where(o => o.Total <= orderFilter.MaxPrice.Value);
            }
            if (!string.IsNullOrEmpty(orderFilter.CustomerNameContains))
            {
                query = query.Where(o => o.Customer.Name.Contains(orderFilter.CustomerNameContains));
            }
            if (orderFilter.OrderContainsProduct is not null)
            {
                query = query.Where(o => o.Products.Contains(orderFilter.OrderContainsProduct));
            }
            if (orderFilter.CustomerType.HasValue)
            {
                query = query.Where(o => o.Customer.CustomerCategory == orderFilter.CustomerType.Value);
            }
            return await query.ToListAsync();
        }
        public async Task<IEnumerable<Order>> GetPendingOrdersAsync()
        {
            return await _db.Orders.Include(o => o.Products).Include(o => o.Customer).Where(o => !o.Pending).ToListAsync();
        }
        public async Task<IEnumerable<Order>> GetByCustomerIdAsync(int id)
        {
            return await _db.Orders.Where(o => o.Customer.Id == id).ToListAsync();
        }

    }
}
