using System.Threading.Tasks;
using BWS.PropertyManagement.Commands;
using BWS.PropertyManagement.DataAccess;
using BWS.PropertyManagement.Events;
using BWS.PropertyManagement.Mappers;
using BWS.PropertyManagement.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Messaging;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BWS.PropertyManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertyController : ControllerBase
    {
        IMessagePublisher _messagePublisher;
        PropertyManagementDBContext _dbContext;

        public PropertyController(PropertyManagementDBContext dbContext, IMessagePublisher messagePublisher)
        {
            _dbContext = dbContext;
            _messagePublisher = messagePublisher;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _dbContext.Property.ToListAsync());
        }

        [HttpGet]
        [Route("{PropertyId}", Name = "GetByPropertyId")]
        public async Task<IActionResult> GetByPropertyId(string PropertyId)
        {
            var Property = await _dbContext.Property.FirstOrDefaultAsync(c => c.PropertyId == PropertyId);
            if (Property == null)
            {
                return NotFound();
            }
            return Ok(Property);
        }

        [HttpPost]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterProperty command)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // insert Property
                    Property Property = command.MapToProperty();
                    _dbContext.Property.Add(Property);
                    await _dbContext.SaveChangesAsync();

                    // send event
                    PropertyRegistered e = command.MapToPropertyRegistered();
                    await _messagePublisher.PublishMessageAsync(e.MessageType, e, "");

                    // return result
                    return CreatedAtRoute("GetByPropertyId", new { PropertyId = Property.PropertyId }, Property);
                }
                return BadRequest();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Unable to save changes. " +
                    "Try again, and if the problem persists " +
                    "see your system administrator.");
                return StatusCode(StatusCodes.Status500InternalServerError);
                throw;
            }
        }
    }
}