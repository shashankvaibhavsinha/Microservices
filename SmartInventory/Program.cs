using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Yarp.ReverseProxy;
using Yarp.ReverseProxy.Transforms;

namespace SmartInventory.ServiceAuth
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Configuration
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json",
                             optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();

            builder.Services.AddControllers();

            builder.Services.AddReverseProxy()
                .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

            builder.Services.AddApiVersioning(options =>
            {
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.ReportApiVersions = true;
            }).AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                var provider = builder.Services.BuildServiceProvider()
                                               .GetRequiredService<IApiVersionDescriptionProvider>();

                foreach (var description in provider.ApiVersionDescriptions)
                {
                    options.SwaggerDoc(description.GroupName, new Microsoft.OpenApi.Models.OpenApiInfo
                    {
                        Title = "SmartInventory API",
                        Version = description.ApiVersion.ToString()
                    });
                }
            });


            var jwtSettings = builder.Configuration.GetSection("Jwt");
            var jwtKey = jwtSettings["Key"];
            //var audiences = jwtSettings["Audience"]!.Split(';');
            if (string.IsNullOrEmpty(jwtKey))
                throw new InvalidOperationException("JWT Key is missing in configuration");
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
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                    };
                });

            builder.Services.AddAuthorization();

            
            //builder.Services.AddReverseProxy()
            //    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
            //    .AddTransforms(transformContext =>
            //    {
            //        // Add a transform to log the destination address
            //        transformContext.AddResponseTransform(async context =>
            //        {
            //            var proxyFeature = context.HttpContext.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpResponseFeature>();
            //            var destination = context.ProxyResponse?.RequestMessage?.RequestUri?.ToString() ?? "Unknown";
            //            Console.WriteLine($"[ServiceAuth] Forwarded request to: {destination}");
            //            await Task.CompletedTask;
            //        });
            //    });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
                app.UseDeveloperExceptionPage(); 
                app.UseSwagger();
                //app.UseSwaggerUI();
                app.UseSwaggerUI(options =>
                {
                    foreach (var description in provider.ApiVersionDescriptions)
                    {
                        options.SwaggerEndpoint(
                            $"/swagger/{description.GroupName}/swagger.json",
                            description.GroupName.ToUpperInvariant()
                        );
                    }
                });
            }

            app.UseHttpsRedirection();

            app.Use(async (context, next) =>
            {
                Console.WriteLine($"{DateTime.Now.ToString("yyyy - MM - dd HH: mm:ss")}");
                Console.WriteLine($"[ServiceAuth] Incoming request: {context.Request.Method} {context.Request.Path}");
                Console.WriteLine($"[ServiceAuth] Auth Header: {context.Request.Headers["Authorization"]}");
                await next();
            });

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.MapReverseProxy(); //.RequireAuthorization();

            app.Run();
        }
    }
}
