using Microsoft.EntityFrameworkCore;
using Personnel.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<PersonnelDb>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("PersonnelDatabase") ?? "Host=localhost;Port=5434;Database=personnel;Username=postgres;Password=postgres"));
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy.WithOrigins(builder.Configuration["Frontend:Origin"] ?? "http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseCors();
using (var scope = app.Services.CreateScope()) { var db = scope.ServiceProvider.GetRequiredService<PersonnelDb>(); await db.Database.MigrateAsync(); }
app.MapGet("/api/personnel", async (PersonnelDb db) => await db.Personnel.OrderBy(x => x.Name).ToListAsync());
app.MapPost("/api/personnel", async (PersonInput input, PersonnelDb db) => { if (string.IsNullOrWhiteSpace(input.Name)) return Results.BadRequest(new { error = "Name is required." }); var person = new Person { Id = Guid.NewGuid(), Name = input.Name.Trim(), Email = input.Email.Trim() }; db.Personnel.Add(person); await db.SaveChangesAsync(); return Results.Created($"/api/personnel/{person.Id}", person); });
app.MapPut("/api/personnel/{id:guid}", async (Guid id, PersonInput input, PersonnelDb db) => { var person = await db.Personnel.FindAsync(id); if (person is null) return Results.NotFound(); if (string.IsNullOrWhiteSpace(input.Name)) return Results.BadRequest(new { error = "Name is required." }); person.Name = input.Name.Trim(); person.Email = input.Email.Trim(); await db.SaveChangesAsync(); return Results.Ok(person); });
app.MapDelete("/api/personnel/{id:guid}", async (Guid id, PersonnelDb db) => { var person = await db.Personnel.Include(x => x.Assignments).FirstOrDefaultAsync(x => x.Id == id); if (person is null) return Results.NotFound(); db.Remove(person); await db.SaveChangesAsync(); return Results.NoContent(); });
app.MapGet("/api/personnel/{id:guid}/assignments", async (Guid id, PersonnelDb db) => await db.Assignments.Where(x => x.PersonnelId == id).ToListAsync());
app.MapPost("/api/personnel/{id:guid}/assignments", async (Guid id, AssignmentInput input, PersonnelDb db) => { if (!await db.Personnel.AnyAsync(x => x.Id == id)) return Results.NotFound(); if (await db.Assignments.AnyAsync(x => x.PersonnelId == id && x.MissionId == input.MissionId)) return Results.Conflict(new { error = "Already assigned." }); var assignment = new MissionAssignment { Id = Guid.NewGuid(), PersonnelId = id, MissionId = input.MissionId, AssignedAt = DateTimeOffset.UtcNow }; db.Assignments.Add(assignment); await db.SaveChangesAsync(); return Results.Created($"/api/personnel/{id}/assignments/{assignment.Id}", assignment); });
app.MapDelete("/api/personnel/{id:guid}/assignments/{assignmentId:guid}", async (Guid id, Guid assignmentId, PersonnelDb db) => { var assignment = await db.Assignments.FirstOrDefaultAsync(x => x.Id == assignmentId && x.PersonnelId == id); if (assignment is null) return Results.NotFound(); db.Remove(assignment); await db.SaveChangesAsync(); return Results.NoContent(); });
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.Run();

public sealed record PersonInput(string Name, string Email);
public sealed record AssignmentInput(Guid MissionId);
