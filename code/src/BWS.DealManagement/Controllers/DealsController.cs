using System;
using System.Threading.Tasks;
using BWS.DealManagement.Commands;
using BWS.DealManagement.DataAccess;
using BWS.DealManagement.Event;
using BWS.DealManagement.Model;
using Infrastructure.Messaging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BWS.DealManagement.Mappers;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BWS.DealManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DealsController : ControllerBase
    {
        IMessagePublisher _messagePublisher;
        DealManagementDBContext _dbContext;

        public DealsController(DealManagementDBContext dbContext, IMessagePublisher messagePublisher)
        {
            _dbContext = dbContext;
            _messagePublisher = messagePublisher;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _dbContext.Deals.ToListAsync());
        }

        [HttpGet]
        [Route("{DealId}", Name = "GetByDealId")]
        public async Task<IActionResult> GetByDealId(string DealId)
        {
            try
            {
                var Deal = await _dbContext.Deals.FirstOrDefaultAsync(c => c.DealId == DealId);
                var contact = await _dbContext.Contact.ToListAsync();
                if (Deal == null)
                {
                    return NotFound();
                }

                return Ok(Deal);
            }
            catch (Exception e)
            {
                return NotFound(e.Message);
            }

        }

        [HttpPost]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterDeal command)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // insert Deal
                    Deal Deal = command.MapToDeal();
                    _dbContext.Deals.Add(Deal);
                    await _dbContext.SaveChangesAsync();

                    DealCreated e = command.MapToDealCreated();
                    await _messagePublisher.PublishMessageAsync(e.MessageType, e, "");

                    // return result
                    return CreatedAtRoute("GetByDealId", new { DealId = Deal.DealId }, Deal);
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