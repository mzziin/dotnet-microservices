using BookingService.Data;
using BookingService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Controllers;

[ApiController]
[Route("bookings")]
public class BookingController(BookingDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await db.Bookings.ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var booking = await db.Bookings.FindAsync(id);
        if (booking is null)
            return NotFound();
        
        return Ok(booking);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Booking booking)
    {
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Booking booking)
    {
        if (id != booking.Id)
            return BadRequest();

        var bookingExists = await db.Bookings.FindAsync(id);
        
        if (bookingExists is null)
            return NotFound();
        
        bookingExists.UserId = booking.UserId;
        bookingExists.EventId = booking.EventId;
        bookingExists.Quantity = booking.Quantity;

        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var booking = await db.Bookings.FindAsync(id);
        if (booking is null)
            return NotFound();

        db.Bookings.Remove(booking);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

