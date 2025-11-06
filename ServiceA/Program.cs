using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Shared.Communication;
using Shared.Messaging;
using System.Text;

namespace SmartInventory.ServiceA
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var jwtSettings = builder.Configuration.GetSection("Jwt");
            //var audiences = jwtSettings["Audience"]!.Split(';');
            // Add JWT Authentication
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
                            Console.WriteLine($"[ServiceA] Raw Authorization: {ctx.Request.Headers["Authorization"]}");
                            Console.WriteLine($"[ServiceA] Extracted Token: {ctx.Token}");
                            return Task.CompletedTask;
                        },
                        OnAuthenticationFailed = ctx =>
                        {
                            Console.WriteLine($"[ServiceA] JWT failed: {ctx.Exception}");
                            return Task.CompletedTask;
                        },
                        OnTokenValidated = ctx =>
                        {
                            Console.WriteLine("[ServiceA] JWT validated successfully!");
                            return Task.CompletedTask;
                        }
                    };
                });

            builder.Services.AddAuthorization();
            //builder.Services.AddSingleton(new KafkaProducer("kafka:9092"));
            builder.Services.AddControllers();

            var app = builder.Build();

            app.UseHttpsRedirection();

            app.Use(async (context, next) =>
            {
                Console.WriteLine($"{DateTime.Now.ToString("yyyy - MM - dd HH: mm:ss")}");
                Console.WriteLine($"[ServiceA] Incoming request: {context.Request.Method} {context.Request.Path}");
                Console.WriteLine($"[ServiceA] Auth Header: {context.Request.Headers["Authorization"]}");
                await next();
            });

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}