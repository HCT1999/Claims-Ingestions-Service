using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace ClaimsIngestionService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    // Basic placeholder for the ingestion Web API
                    webBuilder.UseStartup<Startup>();
                });
    }

    public class Startup 
    {
        // Add controllers, Kafka producer DI, and Swagger
    }
}
