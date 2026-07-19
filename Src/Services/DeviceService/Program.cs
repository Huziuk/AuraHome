using DeviceService.Data;
using DeviceService.Entities;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); 
}

app.UseHttpsRedirection();


app.MapGet("/api/devices", async (AppDbContext db) =>
{
    var devices = await db.Devices.ToListAsync();
    return Results.Ok(devices);
});

app.MapPost("/api/devices", async (DeviceEntity device, AppDbContext db) =>
{
    device.Id = Guid.NewGuid(); 
    
    db.Devices.Add(device);
    await db.SaveChangesAsync();
    
    return Results.Created($"/api/devices/{device.Id}", device);
});

app.Run();