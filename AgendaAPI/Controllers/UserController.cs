using AgendaAPI.Models.DTOs.Requests;
using AgendaAPI.Models.DTOs.Responses;
using AgendaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _users;

        public UsersController(IUserService users)
        {
            _users = users;
        }

        // [HttpGet] public ActionResult<UserDto> GetAll()
        [HttpGet]
        public ActionResult<IEnumerable<UserForReadDto>> GetAll()
        {
            var result = _users.GetAll();
            return Ok(result);
        }

        // [HttpGet("{id}")]
        public ActionResult<UserForReadDto> GetOneById(int id)
        {
            var user = _users.GetById(id);
            if (user is null) return NotFound();
            return Ok(user);
        }

        // [HttpPut("{userId}")]
        [HttpPut("{userId}")]
        public IActionResult UpdateUser([FromBody] UserForUpdateDto dto, int userId)
        {
            try
            {
                _users.Update(dto, userId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // [HttpDelete]
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                _users.RemoveUser(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
