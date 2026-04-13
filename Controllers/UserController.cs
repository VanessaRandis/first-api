using Microsoft.AspNetCore.Mvc;
using Teste.Communication.Requests;
using Teste.Communication.Responses;

namespace Teste.Controllers
{
    public class UserController : MyFirstApiBaseController
    {
        [HttpGet]
        [Route("{id}/{nickname}")] //-->apenas quando no parametro estiver como FromRouter
        [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        
        public IActionResult GetById([FromHeader]int id,[FromHeader] string? nickname)
        {
            var response = new User
            {
                Id = 1,
                Name = "Vanessa",
                Age = 38
            };
            return Ok(response);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResponseRegisterUserJson), StatusCodes.Status201Created)]
        public IActionResult Create([FromBody]RequestRegisterUserJson request)
        {
            var response = new ResponseRegisterUserJson
            {
                Id = 1,
                Name = request.Name
            };
            return Created(string.Empty, response);
        }

        [HttpPut]
        //[Route("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult Update(
            //[FromRoute] int id,
            [FromBody]RequestUpdateUserProfileJson request)
        {
            return NoContent();
        }

        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult Delete([FromRoute] int id)
        {
            return NoContent();
        }


        [HttpGet]
        [ProducesResponseType(typeof(List<User>), StatusCodes.Status200OK)]
        public IActionResult GetAll()
        {
          
            var response = new List<User>()
            {
                new User { Id = 1, Name = "Vanessa", Age = 38 },
                new User { Id = 2, Name = "José", Age = 65 }

            };
            var key = GetCustomKey();
            
            return Ok(key);
            
        }

        [HttpPut("change-password")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult ChangePassword([FromBody] RequestChangePasswordJson request)
        {
            //int id, string oldPassword, string newPassword
            return NoContent();
        }
       


    }

}
