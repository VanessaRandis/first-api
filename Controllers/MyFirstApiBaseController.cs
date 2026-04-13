using Microsoft.AspNetCore.Mvc;

namespace Teste.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class MyFirstApiBaseController : ControllerBase
    {
        public string Author { get; set; } = "Vanessa Randis";

        [HttpGet("healthy")]
        public IActionResult Healthy()
        {
            return Ok("It is working");
        }

        protected string GetCustomKey()
        {
            return Request.Headers["MyKey"].ToString();
        }
    }

}
