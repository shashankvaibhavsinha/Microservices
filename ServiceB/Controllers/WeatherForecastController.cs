using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Http;
using Shared.Communication;

namespace SmartInventory.ServiceB.Controllers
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
                new { Date = DateTime.Now, TempC = 25, Summary = "Service B Sunny" },
                new { Date = DateTime.Now.AddDays(1), TempC = 28, Summary = "Service B Cloudy" }
            };
            return Ok(forecast);
        }
        [HttpGet("ForecastFromServiceA")]
        public async Task<IActionResult> GetForecastFromServiceA()
        {
            var token = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:6001");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetStringAsync("/api/weather/forecast");
            return Content(response, "application/json");
        }
        [HttpGet("ForecastServiceA")]
        public async Task<IActionResult> GetForecastServiceA()
        {
            var response = await _serviceCaller.CallAsync("ServiceA", "/api/weather/forecast");
            return Content(response, "application/json");
        }
    }
}
