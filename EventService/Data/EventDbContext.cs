using Microsoft.EntityFrameworkCore;
using EventService.Models;

namespace EventService.Data;

public class EventDbContext(
    DbContextOptions<EventDbContext> options
) : DbContext(options)
{
    public DbSet<Event> Events => Set<Event>();
}