using Contracts.Users;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using UserService.Data;

namespace UserService.Grpc;

public class UserGrpcService(UserDbContext db)
    : UserRpc.UserRpcBase
{
    public override async Task<CheckUserResponse> CheckUser(
        CheckUserRequest request,
        ServerCallContext context)
    {
        var exists = await db.Users.AnyAsync(
            u => u.Id == request.UserId,
            context.CancellationToken
        );

        return new CheckUserResponse
        {
            Exists = exists
        };
    }
}