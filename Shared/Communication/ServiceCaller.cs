using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Shared.Communication
{
    public class ServiceCaller : IServiceCaller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        private static Dictionary<string, string>? _serviceUrls;

        public ServiceCaller(IHttpClientFactory httpClientFactory, 
                             IHttpContextAccessor httpContextAccessor,
                             IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
        }

        private async Task EnsureServiceUrlsLoaded()
        {
            if (_serviceUrls != null) return;

            var client = _httpClientFactory.CreateClient();
            var serviceAuthUrl = _configuration["ServiceUrls:ServiceAuth"]; // point to ServiceAuth itself

            var response = await client.GetAsync($"{serviceAuthUrl}/config/serviceurls");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            _serviceUrls = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(json);
        }

        public async Task<string> CallAsync(string serviceName, string path)
        {
            // Resolve service dynamically (could come from config/env/service discovery later)
            //var baseUrl = serviceName switch
            //{
            //    "ServiceB" => "https://localhost:6002",
            //    "ServiceA" => "https://localhost:6001",
            //    _ => throw new ArgumentException($"Unknown service: {serviceName}")
            //};

            await EnsureServiceUrlsLoaded();
            if (!_serviceUrls!.TryGetValue(serviceName, out var baseUrl))
                throw new ArgumentException($"Unknown service: {serviceName}");

            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(baseUrl);

            // Forward the token from the incoming request
            var token = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));
            }

            var response = await client.GetAsync(path);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
