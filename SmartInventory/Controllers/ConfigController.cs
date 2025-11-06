using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("config")]
public class ConfigController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public ConfigController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet("serviceurls")]
    public IActionResult GetServiceUrls()
    {
        var urls = _configuration.GetSection("ServiceUrls").Get<Dictionary<string, string>>();
        return Ok(urls);
    }

    [HttpGet("jwt")]
    public IActionResult GetJWTDetails()
    {
        var urls = _configuration.GetSection("Jwt").Get<Dictionary<string, string>>();
        return Ok(urls);
    }
}
