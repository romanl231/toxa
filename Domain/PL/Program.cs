using AL.Commands;

using DAL;

using Domain.Abstraction;
using Domain.Repositories;

using MediatR;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

using WebApplication1.DTO;
using WebApplication1.Mapping;

var builder = WebApplication.CreateBuilder(args);

var keepAliveConnection = new SqliteConnection("DataSource=:memory:");
keepAliveConnection.Open();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlite(keepAliveConnection);
});
builder.Services.AddMediatR(options => options.RegisterServicesFromAssemblyContaining<AddOrderCommandHandler>());
builder.Services.AddScoped<ISessionRepository, SessionRepository>()
    .AddScoped<IClientRepository, ClientRepository>()
    .AddScoped<IUnitOfWork, EfUnitOfWork>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/orders", async (
        AddOrderRequestDto dto,
        ISender sender,
        CancellationToken ct) =>
    {
        var command = dto.ToCommand();
        
        if(command == null) return Results.BadRequest();
        
        await sender.Send(command, ct);
        return Results.Created("/orders", null);
    })
    .WithName("AddOrder")
    .WithOpenApi();

app.Run();

