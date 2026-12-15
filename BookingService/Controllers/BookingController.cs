using BookingService.Clients;
using BookingService.Data;
using BookingService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Controllers;

[ApiController]
[Route("bookings")]
public class BookingController(
    BookingDbContext db,
    UserClient userClient,
    EventClient eventClient
    ) : ControllerBase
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
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (booking.Quantity <= 0)
            return BadRequest("Quantity must be greater than zero.");

        try
        {
            var userExists = userClient.UserExistsAsync(booking.UserId);
            var eventExists = eventClient.EventExistsAsync(booking.EventId);

            await Task.WhenAll (userExists, eventExists);

            if (!await userExists)
                return BadRequest("User does not exist.");

            if (!await eventExists)
                return BadRequest("Event does not exist.");
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(503, $"Error communicating with external services: {ex.Message}");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }

        booking.Id = 0; // Ensure the ID is set to 0 so that EF Core generates a new ID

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

    [HttpGet("me")]
    public async Task<IActionResult> GetMyBookings()
    {
        return Ok("Booking service is running");
    }
}

