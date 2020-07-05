using System;
using System.Threading.Tasks;
using BWS.DealManagement.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BWS.DealManagement.Controllers
{
    [Route("/api/[controller]")]
    public class RefDataController : Controller
    {
        private readonly DealManagementDBContext _context;

        public RefDataController(DealManagementDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("contacts")]
        public async Task<IActionResult> GetContacts()
        {
            return Ok(await _context.Contact.ToListAsync());
        }

        [HttpGet]
        [Route("contacts/{contactId}")]
        public async Task<IActionResult> GetContactByContactId(string contactId)
        {
            try
            {
                var contact = await _context.Contact.FindAsync(contactId);

                if (contact == null)
                {
                    return NotFound();
                }

                return Ok(contact);
            }
            catch (Exception e)
            {
                return NotFound(e.Message);
            }
        }

        [HttpGet]
        [Route("properties")]
        public async Task<IActionResult> GetProperties()
        {
            return Ok(await _context.Property.ToListAsync());
        }

        [HttpGet]
        [Route("property/{propertyId}")]
        public async Task<IActionResult> GetPropertyByPropertyId(string propertyId)
        {
            var property = await _context.Property.FindAsync(propertyId);
            if (property == null)
            {
                return NotFound();
            }
            return Ok(property);
        }
    }
}
