using OrderService.Application.Interfaces.Repositories;
using OrderService.Domain.AggregateModels.OrderModels;
using OrderService.Infrastructure.Context;

namespace OrderService.Infrastructure.Repositories
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(OrderDbContext context) : base(context)
        {
        }
    }
}
