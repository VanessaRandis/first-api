using Microsoft.AspNetCore.Mvc;
using Teste.Entities;

namespace Teste.Controllers
{
 
    public class DeviceController : MyFirstApiBaseController
    {
        [HttpGet]
        public IActionResult Get()
        {
            var key = GetCustomKey();
            return Ok(key);
           
        }
    }
}
