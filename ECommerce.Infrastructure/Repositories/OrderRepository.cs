using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Domain.Queries;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repositories
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Order>> GetByCustomerAsync(Guid customerId) =>
            await _dbSet
                .Include(o => o.Items)
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

        public async Task<IEnumerable<Order>> GetByStatusAsync(OrderStatus status) =>
            await _dbSet.Where(o => o.Status == status).ToListAsync();

        public async Task<Order?> GetWithDetailsAsync(Guid orderId) => 
            await _dbSet
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .Include(o => o.Customer)
                .Include(o => o.Payment)
                .Include(o => o.Shipment)
                .Include(o => o.StatusHistory)
                .FirstOrDefaultAsync(o => o.Id == orderId);

        public async Task<PagedResult<Order>> SearchAsync(OrderSearchCriteria criteria)
        {
            var customerId = criteria.CustomerId;
            var status = criteria.Status;
            var from = criteria.CreatedFromUtc;
            var to = criteria.CreatedToUtcExclusive;

            var query = _dbSet.AsNoTracking();

            if (customerId.HasValue) query = query.Where(o => o.CustomerId == customerId.Value);
            if (status.HasValue) query = query.Where(o => o.Status == status.Value);
            if (from.HasValue) query = query.Where(o => o.CreatedAt >= from.Value);
            if (to.HasValue) query = query.Where(o => o.CreatedAt < to.Value);

            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((criteria.Page - 1) * criteria.PageSize)
                .Take(criteria.PageSize)
                .Include(o => o.Customer)
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .AsSplitQuery()
                .ToListAsync();

            return new PagedResult<Order>(items, total);
        }
    }
}
