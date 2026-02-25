
using Microsoft.EntityFrameworkCore;
using Polly;
using Microsoft.Extensions.Caching.Distributed;
using Polly.Extensions.Http;
using OrderService.Infrastructure.Data;
using MediatR;
using OrderService.Application.Interfaces;
using OrderService.Infrastructure.Messaging;
namespace OrderService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseMySql(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    ServerVersion.AutoDetect(
                        builder.Configuration.GetConnectionString("DefaultConnection")
                    )
                ));

            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = "localhost:6379";//redis server
                options.InstanceName = "OrderService_";
            });


            builder.Services.AddHttpClient("CustomerService", client =>
            {
                client.BaseAddress = new Uri("https://localhost:7120/");
            })
            .AddPolicyHandler(GetCircuitBreakerPolicy());

            builder.Services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));


            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddSingleton<IMessagePublisher, RabbitMqPublisher>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();

            // CIRCUIT BREAKER POLICY METHOD
            static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
            {
                return HttpPolicyExtensions
                    .HandleTransientHttpError()
                    .CircuitBreakerAsync(
                        handledEventsAllowedBeforeBreaking: 3,
                        durationOfBreak: TimeSpan.FromSeconds(30)
                    );
            }
        }
    }
}
