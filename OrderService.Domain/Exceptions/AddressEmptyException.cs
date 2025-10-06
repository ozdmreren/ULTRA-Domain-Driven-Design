namespace OrderService.Domain.Exceptions
{
    public class AddressEmptyException : Exception
    {
        public AddressEmptyException() : base() { }
        public AddressEmptyException(string message) : base(message) { }
    }
}
