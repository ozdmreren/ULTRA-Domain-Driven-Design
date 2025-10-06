using MediatR;
using OrderService.Domain.AggregateModels.OrderModels;

namespace OrderService.Domain.Events
{
    public class OrderStartedDomainEvent : INotification
    {
        public OrderStartedDomainEvent(string userName, Order order)
        {
            UserName = userName;
            Order = order ?? throw new ArgumentNullException(nameof(order));
        }
        public string UserName { get; }
        public Order Order { get; }
    }
}
