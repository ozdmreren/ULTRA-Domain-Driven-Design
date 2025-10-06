using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OrderService.Infrastructure.Context
{
    public class OrderDbContextDesignFactory : IDesignTimeDbContextFactory<OrderDbContext>
    {
        public OrderDbContext CreateDbContext(string[] args)
        {
            string connectionString = "Data Source=localhost; Initial Catalog=order;Trusted_Connection=True;Integrated Security=True;TrustServerCertificate=True;";

            DbContextOptionsBuilder<OrderDbContext> optionsBuilder = new DbContextOptionsBuilder<OrderDbContext>().UseSqlServer(connectionString);

            return new OrderDbContext(optionsBuilder.Options, null);
        }
    }
}
