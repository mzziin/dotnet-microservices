using BookingService.Clients;
using BookingService.Data;
using BookingService.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Contracts.Users;
using Contracts.Events;
using Grpc.Core;

namespace BookingService.Controllers;

[ApiController]
[Route("bookings")]
public class BookingsController(
    BookingDbContext db,
    UserRpc.UserRpcClient userClient,
    EventRpc.EventRpcClient eventClient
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
    public async Task<IActionResult> Create(Booking booking, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (booking.Quantity <= 0)
            return BadRequest("Quantity must be greater than zero.");

        try
        {
            var userResponse = await userClient.CheckUserAsync(
                new CheckUserRequest
                {
                    UserId = booking.UserId
                },
                deadline: DateTime.UtcNow.AddSeconds(5),
                cancellationToken: ct
            );

            if (!userResponse.Exists)
                return BadRequest("User does not exist");

            var eventResponse = await eventClient.CheckEventAsync(
                new CheckEventRequest
                {
                    EventId = booking.EventId
                },
                deadline: DateTime.UtcNow.AddSeconds(5),
                cancellationToken: ct
            );

            if (!eventResponse.Exists)
                return BadRequest($"Event with ID {booking.EventId} does not exist.");
        }
        catch (RpcException ex)
            when (ex.StatusCode == Grpc.Core.StatusCode.Unavailable)
        {
            return StatusCode(503, "Service unavailable");
        }
        catch (RpcException ex)
            when (ex.StatusCode == Grpc.Core.StatusCode.DeadlineExceeded)
        {
            return StatusCode(504, "Service request timed out");
        }

        booking.Id = 0; // Ensure the ID is set to 0 so that EF Core generates a new ID

        db.Bookings.Add(booking);
        await db.SaveChangesAsync(ct);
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

