using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ServiceB.Consumers;
using Shared.Business.Handlers;
using Shared.Business;
using Shared.Messaging;
using System.Text;
using Shared.Communication;

namespace SmartInventory.ServiceB
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var jwtSettings = builder.Configuration.GetSection("Jwt");

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddHttpClient();
            builder.Services.AddScoped<IServiceCaller, ServiceCaller>();
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings["Issuer"],
                        ValidAudience = jwtSettings["Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtSettings["Key"]!))
                    };
                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = ctx =>
                        {
                            Console.WriteLine($"[ServiceB] Raw Authorization: {ctx.Request.Headers["Authorization"]}");
                            Console.WriteLine($"[ServiceB] Extracted Token: {ctx.Token}");
                            return Task.CompletedTask;
                        },
                        OnAuthenticationFailed = ctx =>
                        {
                            Console.WriteLine($"[ServiceB] JWT failed: {ctx.Exception}");
                            return Task.CompletedTask;
                        },
                        OnTokenValidated = ctx =>
                        {
                            Console.WriteLine("[ServiceB] JWT validated successfully!");
                            return Task.CompletedTask;
                        }
                    };
                });

            //builder.Services.AddSingleton(new KafkaConsumer("kafka:9092", "serviceb-group", "serviceB.requests"));
            //builder.Services.AddSingleton(new KafkaProducer("kafka:9092"));
            //builder.Services.AddSingleton<IActionHandler, DoWorkHandler>();
            //builder.Services.AddSingleton<IActionHandler, StatusCheckHandler>();
            //builder.Services.AddSingleton<ActionHandlerFactory>();
            //builder.Services.AddHostedService<ServiceBConsumer>();

            builder.Services.AddAuthorization();
            builder.Services.AddControllers();

            var app = builder.Build();

            app.UseHttpsRedirection();

            app.Use(async (context, next) =>
            {
                Console.WriteLine($"{DateTime.Now.ToString("yyyy - MM - dd HH: mm:ss")}");
                Console.WriteLine($"[ServiceB] Incoming request: {context.Request.Method} {context.Request.Path}");
                Console.WriteLine($"[ServiceB] Auth Header: {context.Request.Headers["Authorization"]}");
                await next();
            });

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}