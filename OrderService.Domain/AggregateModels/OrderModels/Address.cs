using OrderService.Domain.SeedWork;

namespace OrderService.Domain.AggregateModels.OrderModels
{
    public sealed record Address : IValueObject
    {
        public string City { get; private set; } = String.Empty;
        public string Street { get; private set; } = String.Empty;
        public string Country { get; private set; } = String.Empty;

        public Address()
        {

        }

        public Address(string city, string street, string country)
        {
            City = city;
            Street = street;
            Country = country;
        }
    }
}
