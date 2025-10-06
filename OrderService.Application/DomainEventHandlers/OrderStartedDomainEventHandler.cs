using MediatR;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Domain.Events;

namespace OrderService.Application.DomainEventHandlers
{
    public class OrderStartedDomainEventHandler : INotificationHandler<OrderStartedDomainEvent>
    {
        private readonly IBuyerRepository buyerRepository;
        public OrderStartedDomainEventHandler(IBuyerRepository buyerRepository)
        {
            Console.WriteLine("I am your god ");
            this.buyerRepository = buyerRepository ?? throw new ArgumentNullException(nameof(buyerRepository));
        }
        public Task Handle(OrderStartedDomainEvent notification, CancellationToken cancellationToken)
        {
            Console.WriteLine($"{typeof(OrderStartedDomainEventHandler).Name} is worked");

            var buyer = buyerRepository.Select(b => b.Name);

            if (buyer is null)
            {
                buyer = new Domain.AggregateModels.BuyerModels.Buyer(notification.UserName);
                buyerRepository.Add(buyer);
            }

            return Task.CompletedTask;
        }
    }
}
