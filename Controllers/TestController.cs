using Microsoft.AspNetCore.Mvc;

namespace myapp.Controllers;

[ApiController]
[Route("[controller]")]
public class TestController : ControllerBase
{
    [HttpGet("/test-response")]
    public string Get()
    {
        return "Hola Mundo";
    }
}
