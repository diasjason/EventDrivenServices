using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BWS.ContactManagement.Commands;
using BWS.ContactManagement.DataAccess;
using BWS.ContactManagement.Events;
using BWS.ContactManagement.Mappers;
using BWS.ContactManagement.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Messaging;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BWS.ContactManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        IMessagePublisher _messagePublisher;
        ContactManagementDBContext _dbContext;

        public ContactsController(ContactManagementDBContext dbContext, IMessagePublisher messagePublisher)
        {
            _dbContext = dbContext;
            _messagePublisher = messagePublisher;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _dbContext.Contacts.ToListAsync());
        }

        [HttpGet]
        [Route("{ContactId}", Name = "GetByContactId")]
        public async Task<IActionResult> GetByContactId(string ContactId)
        {
            var Contact = await _dbContext.Contacts.FirstOrDefaultAsync(c => c.ContactId == ContactId);
            if (Contact == null)
            {
                return NotFound();
            }
            return Ok(Contact);
        }

        [HttpPost]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterContact command)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // insert Contact
                    Contact Contact = command.MapToContact();
                    _dbContext.Contacts.Add(Contact);
                    await _dbContext.SaveChangesAsync();

                    // send event
                    ContactRegistered e = command.MapToContactRegistered();
                    await _messagePublisher.PublishMessageAsync(e.MessageType, e, "");

                    // return result
                    return CreatedAtRoute("GetByContactId", new { ContactId = Contact.ContactId }, Contact);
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