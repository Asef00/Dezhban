using Microsoft.EntityFrameworkCore;
using Notification.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<NotificationDb>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("NotificationDatabase") ?? "Host=localhost;Port=5435;Database=notification;Username=postgres;Password=postgres"));
builder.Services.AddHostedService<MissionEventConsumer>();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy.WithOrigins(builder.Configuration["Frontend:Origin"] ?? "http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseCors();
using (var scope = app.Services.CreateScope()) { var db = scope.ServiceProvider.GetRequiredService<NotificationDb>(); await db.Database.MigrateAsync(); }
app.MapGet("/api/notifications", async (NotificationDb db, int page = 1, int pageSize = 20) => { page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100); var query = db.Notifications.AsNoTracking().OrderByDescending(x => x.OccurredAt); return Results.Ok(new { items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(), page, pageSize, totalCount = await db.Notifications.CountAsync() }); });
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.Run();
