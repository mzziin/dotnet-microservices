using System.Net;

namespace BookingService.Clients;

public class UserClient(HttpClient httpClient)
{
    public async Task<bool> CheckUserExistsAsync(int userId, CancellationToken ct = default)
    {
        using var response = await httpClient.GetAsync($"users/{userId}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return false;
        
        response.EnsureSuccessStatusCode();

        return true;    
    }
}
