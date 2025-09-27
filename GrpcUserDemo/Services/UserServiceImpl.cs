using Grpc.Core;
using Google.Protobuf.WellKnownTypes;
using System.Collections.Concurrent;
using GrpcUserDemo; // <-- namespace تولید شده از proto

namespace GrpcUserDemo.Services
{
    public class UserServiceImpl : UserService.UserServiceBase
    {
        private static readonly ConcurrentDictionary<int, User> Users = new();
        private static int nextId = 1;

        public override Task<CreateUserResponse> CreateUser(CreateUserRequest request, ServerCallContext context)
        {
            var user = request.User;

            if (string.IsNullOrEmpty(user.NationalCode))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "National code is required"));

            user.Id = nextId++;
            Users[user.Id] = user;
            return Task.FromResult(new CreateUserResponse { User = user });
        }

        public override Task<GetUserResponse> GetUser(GetUserRequest request, ServerCallContext context)
        {
            if (!Users.TryGetValue(request.Id, out var user))
                throw new RpcException(new Status(StatusCode.NotFound, "User not found"));

            return Task.FromResult(new GetUserResponse { User = user });
        }

        public override Task<UpdateUserResponse> UpdateUser(UpdateUserRequest request, ServerCallContext context)
        {
            var user = request.User;
            if (!Users.ContainsKey(user.Id))
                throw new RpcException(new Status(StatusCode.NotFound, "User not found"));

            Users[user.Id] = user;
            return Task.FromResult(new UpdateUserResponse { User = user });
        }

        public override Task<DeleteUserResponse> DeleteUser(DeleteUserRequest request, ServerCallContext context)
        {
            if (!Users.TryRemove(request.Id, out _))
                throw new RpcException(new Status(StatusCode.NotFound, "User not found"));

            return Task.FromResult(new DeleteUserResponse { Success = true });
        }

        public override Task<ListUsersResponse> ListUsers(ListUsersRequest request, ServerCallContext context)
        {
            var response = new ListUsersResponse();
            response.Users.AddRange(Users.Values);
            Console.WriteLine($"[SELECT] Returning {Users.Count} users");
            return Task.FromResult(response);
        }

    }
}
