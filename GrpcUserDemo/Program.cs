var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<GrpcUserDemo.Services.UserServiceImpl>();
app.MapGet("/", () => "Use a gRPC client to communicate with this service.");

app.Run(); 
