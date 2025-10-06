using MediatR;

namespace OrderService.Domain.SeedWork
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; }
        private List<INotification> domainEvents;
        public IReadOnlyCollection<INotification> DomainEvents => domainEvents;
        public void AddDomainEvent(INotification notification)
        {
            domainEvents ??= new List<INotification>();
            domainEvents.Add(notification);

            foreach (var notif in domainEvents)
            {
                Console.WriteLine(notif);
                Console.WriteLine("SA");
            }
        }
        public void ClearDomainEvents()
        {
            domainEvents.Clear();
        }
    }
}
