using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.DomainEventHandlers;
using OrderService.Domain.Events;

namespace OrderService.Application.Extension
{
    public static class ServiceRegistration
    {
        private static readonly string licenseKey = "eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxNzg4ODI1NjAwIiwiaWF0IjoiMTc1NzM2MjQwNSIsImFjY291bnRfaWQiOiIwMTk5MmFmNGY1MmU3ZjhkOWYzMmIxNmEwZWFiMjQyYSIsImN1c3RvbWVyX2lkIjoiY3RtXzAxazRuZmNnMDNuYmthd3h3OHl4bXk3OG40Iiwic3ViX2lkIjoiLSIsImVkaXRpb24iOiIwIiwidHlwZSI6IjIifQ.ng1R4G39aAfA83OmcZeL82BE3czL1YFc_gVWQGz24WnrYOw4oGE-FUWkWV-oEKlK8BoP59XcuXYSYaTS6Dpx-10wAwQ8bFUWNa9imKqTLgskXa8TgTxPLEw2os3etjQnvUwrIrn4-avNVrxGsdjCjxYdVQ0oGhBofjEqpnktxkKFP281DLpNSb_z_BWFHaYw8nEDs9OfNY2a0qijppJ7ZPmfjbAUDEyaeDNTQIQZzi8XigSc_nGcpVhW2lNmbw_Iny0cgtihkRlbGX0aX1OGVwkjDZbtveRLdP7KRSjo3AGTpICFUWfO2rGRRZIxOIZsW_hGbU4ua6pUUEdiP4bp7Q";
        public static IServiceCollection AddApplicationRegistration(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblies(
                    typeof(OrderStartedDomainEventHandler).Assembly,
                    typeof(OrderStartedDomainEvent).Assembly
                    );

                cfg.LicenseKey = licenseKey;
            });

            return services;
        }
    }
}
