using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Communication;
using System.Net.Http.Headers;

namespace SmartInventory.ServiceA.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WeatherController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IServiceCaller _serviceCaller;
        public WeatherController(IHttpClientFactory httpClientFactory, IServiceCaller serviceCaller)
        {
            _httpClientFactory = httpClientFactory;
            _serviceCaller = serviceCaller;
        }
        [HttpGet("forecast")]
        public IActionResult GetForecast()
        {
            var forecast = new[]
            {
                new { Date = DateTime.Now, TempC = 25, Summary = "Service A Sunny" },
                new { Date = DateTime.Now.AddDays(1), TempC = 28, Summary = "Service A Cloudy" }
            };
            return Ok(forecast);
        }

        [HttpGet("ForecastFromServiceB")]
        public async Task<IActionResult> GetForecastFromServiceB()
        {
            var token = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:6002");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetStringAsync("/api/weather/forecast");
            return Content(response, "application/json");
        }

        [HttpGet("ForecastServiceB")]
        public async Task<IActionResult> GetForecastServiceB()
        {
            var response = await _serviceCaller.CallAsync("ServiceB", "/api/weather/forecast");
            return Content(response, "application/json");
        }
    }
}
