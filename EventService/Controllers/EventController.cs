using EventService.Data;
using EventService.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventService.Controllers;

    [ApiController]
    [Route("events")]
    public class EventController(EventDbContext db) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await db.Events.ToListAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var eventItem = await db.Events.FindAsync(id);
            if (eventItem is null)
                return NotFound();
            
            return Ok(eventItem);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Event eventItem)
        {
            db.Events.Add(eventItem);
            await db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = eventItem.Id }, eventItem);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Event eventItem)
        {
            if (id != eventItem.Id)
                return BadRequest();

            var eventExists = await db.Events.FindAsync(id);
            
            if (eventExists is null)
                return NotFound();
            
            eventExists.Name = eventItem.Name;
            eventExists.Location = eventItem.Location;
            eventExists.Date = eventItem.Date;
            eventExists.TicketPrice = eventItem.TicketPrice;

            await db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eventItem = await db.Events.FindAsync(id);
            if (eventItem is null)
                return NotFound();

            db.Events.Remove(eventItem);
            await db.SaveChangesAsync();
            return NoContent();
        }
    }
