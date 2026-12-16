using Contracts.Events;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using EventService.Data;

namespace EventService.Grpc;

public class EventGrpcService(EventDbContext db)
    : EventRpc.EventRpcBase
{
    public override async Task<CheckEventResponse> CheckEvent(
        CheckEventRequest request,
        ServerCallContext context)
    {
        var exists = await db.Events.AnyAsync(
            e => e.Id == request.EventId,
            context.CancellationToken
        );

        return new CheckEventResponse
        {
            Exists = exists
        };
    }
}