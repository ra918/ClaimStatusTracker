
using ClaimStatusTracker.Api.Services;
using ClaimStatusTracker.Application.Services;
using ClaimStatusTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddDbContext<ClaimDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register application services
builder.Services.AddScoped<ClaimStatusChangeService>();

// Register local notification vendor
builder.Services.AddSingleton<
    ILocalNotificationVendor,
    LocalNotificationVendor>();

// Register notification background worker
builder.Services.AddHostedService<NotificationOutboxWorker>();

var app = builder.Build();

// Apply database migrations and seed sample claims
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ClaimDbContext>();

    await dbContext.Database.MigrateAsync();

    await ClaimDataSeeder.SeedAsync(dbContext);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
