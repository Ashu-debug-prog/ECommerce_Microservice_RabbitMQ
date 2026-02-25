using MediatR;
using Microsoft.EntityFrameworkCore;
using CustomerService.Infrastructure.Data;
using CustomerService.Infrastructure.Messaging;
using CustomerService.Application.Commands;

using FluentValidation;

namespace CustomerService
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

            // ✅ REGISTER MEDIATR (YOU MISSED THIS)
            builder.Services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

            // ✅ REGISTER VALIDATION PIPELINE
            builder.Services.AddTransient(
                typeof(IPipelineBehavior<,>),
                typeof(ValidationBehavior<,>));

            // ✅ REGISTER FLUENT VALIDATORS
            builder.Services.AddValidatorsFromAssemblyContaining<CreateCustomerCommand>();

            builder.Services.AddHostedService<OrderCreatedConsumer>();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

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
        }
    }
}