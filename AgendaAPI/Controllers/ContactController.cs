using AgendaAPI.Models.DTOs.Requests;
using AgendaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _contacts;

        public ContactsController(IContactService contacts)
        {
            _contacts = contacts;
        }

        // [HttpGet] public IActionResult GetAll()
        // Para listar como en el diagrama, pedimos el userId por query (?userId=123)
        [HttpGet]
        public IActionResult GetAll([FromQuery] int userId)
        {
            if (userId <= 0) return BadRequest("Query param 'userId' es requerido.");
            var list = _contacts.GetAllByUser(userId);
            return Ok(list);
        }

        // [HttpGet("{contactId}")]
        [HttpGet("{contactId}")]
        public IActionResult GetOne(int contactId)
        {
            var c = _contacts.GetByContactId(contactId);
            if (c is null) return NotFound();
            return Ok(c);
        }

        // [HttpPost] public IActionResult CreateContact(CreateAndUpdateContactDto createContactDto)
        // Necesitamos el owner: lo pasamos por query (?userId=123) o luego por claims.
        [HttpPost]
        public IActionResult CreateContact([FromBody] ContactForCreateDto createContactDto,
                                           [FromQuery] int userId)
        {
            if (userId <= 0) return BadRequest("Query param 'userId' es requerido.");
            try
            {
                var created = _contacts.Create(createContactDto, userId);
                return CreatedAtAction(nameof(GetOne), new { contactId = created.Id }, created);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Usuario dueño no encontrado.");
            }
        }

        // [HttpPut] [Route("{contactId}")]
        [HttpPut("{contactId}")]
        public IActionResult UpdateContact([FromBody] ContactForUpdateDto dto, int contactId)
        {
            try
            {
                _contacts.Update(dto, contactId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // [HttpDelete] [Route("{contactId}")]
        [HttpDelete("{contactId}")]
        public IActionResult Delete(int contactId)
        {
            try
            {
                _contacts.Delete(contactId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
