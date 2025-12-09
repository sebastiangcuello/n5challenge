using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using N5Challenge.Domain.Interfaces;
using N5Challenge.Infrastructure.Data;
using N5Challenge.Infrastructure.Messaging;
using N5Challenge.Infrastructure.Search;
using System.Linq;

namespace N5Challenge.Tests.Integration
{
    public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureTestServices(services =>
            {
                var descriptors = services.Where(
                    d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>) ||
                         d.ServiceType == typeof(DbContextOptions)).ToList();

                foreach (var d in descriptors)
                {
                    services.Remove(d);
                }

                var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
                optionsBuilder.UseInMemoryDatabase("InMemoryDbForTesting");

                services.AddSingleton<DbContextOptions<ApplicationDbContext>>(optionsBuilder.Options);
                services.AddSingleton<DbContextOptions>(optionsBuilder.Options);

                services.AddSingleton(Mock.Of<IKafkaProducer>());
                services.AddSingleton(Mock.Of<IElasticSearchService>());

                var sp = services.BuildServiceProvider();
                using (var scope = sp.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    db.Database.EnsureCreated();
                }
            });
        }
    }
}
