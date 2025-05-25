using Mc2.CrudTest.Presentation.Server.Application;
using Mc2.CrudTest.Presentation.Server.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();
app.UseApplicationServices();


app.Run();