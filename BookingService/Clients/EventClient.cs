using System.Net;

namespace BookingService.Clients;

public class EventClient(HttpClient httpClient)
{
    public async Task<bool> CheckEventExistsAsync(int eventId, CancellationToken ct = default)
    {
        using var response = await httpClient.GetAsync($"events/{eventId}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return false;
        
        response.EnsureSuccessStatusCode();

        return true;
    }
}