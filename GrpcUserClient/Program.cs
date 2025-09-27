using System;
using System.Threading.Tasks;
using Grpc.Net.Client;
using GrpcUserDemo;
using Google.Protobuf.WellKnownTypes;

class Program
{
    static async Task Main()
    {
        using var channel = GrpcChannel.ForAddress("https://localhost:7231");
        var client = new UserService.UserServiceClient(channel);

        while (true)
        {
            Console.WriteLine("\nSelect operation: create / read / update / delete / select/ exit");
            Console.Write("Operation: ");
            string operation = Console.ReadLine()?.ToLower();

            if (operation == "exit")
                break;

            try
            {
                switch (operation)
                {
                    case "create":
                        var newUser = ReadUserInput();
                        var createResp = await client.CreateUserAsync(new CreateUserRequest { User = newUser });
                        Console.WriteLine($"[CREATE] User Id: {createResp.User.Id}, Name: {createResp.User.FirstName} {createResp.User.LastName}");
                        break;

                    case "read":
                        Console.Write("Enter User Id: ");
                        int readId = int.Parse(Console.ReadLine()!);
                        var getResp = await client.GetUserAsync(new GetUserRequest { Id = readId });
                        Console.WriteLine($"[READ] User: {getResp.User.FirstName} {getResp.User.LastName}, National Code: {getResp.User.NationalCode}");
                        break;

                    case "update":
                        Console.Write("Enter User Id to update: ");
                        int updateId = int.Parse(Console.ReadLine()!);
                        var updatedUser = ReadUserInput();
                        updatedUser.Id = updateId;
                        var updateResp = await client.UpdateUserAsync(new UpdateUserRequest { User = updatedUser });
                        Console.WriteLine($"[UPDATE] Updated LastName: {updateResp.User.LastName}");
                        break;

                    case "delete":
                        Console.Write("Enter User Id to delete: ");
                        int deleteId = int.Parse(Console.ReadLine()!);
                        var deleteResp = await client.DeleteUserAsync(new DeleteUserRequest { Id = deleteId });
                        Console.WriteLine($"[DELETE] Deleted: {deleteResp.Success}");
                        break;

                    case "select":
                        var listResp = await client.ListUsersAsync(new ListUsersRequest());
                        Console.WriteLine($"[SELECT] Total Users: {listResp.Users.Count}");
                        foreach (var u in listResp.Users)
                        {
                            Console.WriteLine($"Id: {u.Id}, Name: {u.FirstName} {u.LastName}, NationalCode: {u.NationalCode}");
                        }
                        break;


                    default:
                        Console.WriteLine("Unknown operation. Try again.");
                        break;
                }
            }
            catch (Grpc.Core.RpcException ex)
            {
                Console.WriteLine($"Error: {ex.Status.Detail}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    static User ReadUserInput()
    {
        Console.Write("First Name: ");
        string firstName = Console.ReadLine()!;
        Console.Write("Last Name: ");
        string lastName = Console.ReadLine()!;
        Console.Write("National Code: ");
        string nationalCode = Console.ReadLine()!;
        Console.Write("Birth Date (yyyy-MM-dd): ");
        DateTime birthDate = DateTime.Parse(Console.ReadLine()!);

        return new User
        {
            FirstName = firstName,
            LastName = lastName,
            NationalCode = nationalCode,
            BirthDate = Timestamp.FromDateTime(birthDate.ToUniversalTime())
        };
    }
}
