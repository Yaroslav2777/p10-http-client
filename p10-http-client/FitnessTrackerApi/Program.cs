using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "FitnessTracker API", Version = "v1" });
});

builder.Services.AddDbContext<FitnessDbContext>(opt => opt.UseInMemoryDatabase("FitnessTrackerDb"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/workouts", async (FitnessDbContext db) => await db.Workouts.ToListAsync());

app.MapGet("/workouts/{id}", async (int id, FitnessDbContext db) =>
{
    var workout = await db.Workouts.FindAsync(id);
    return workout is not null ? Results.Ok(workout) : Results.NotFound();
});

app.MapPost("/workouts", async (Workout workout, FitnessDbContext db) =>
{
    db.Workouts.Add(workout);
    await db.SaveChangesAsync();
    return Results.Created($"/workouts/{workout.WorkoutId}", workout);
});

app.MapPut("/workouts/{id}", async (int id, Workout updated, FitnessDbContext db) =>
{
    var workout = await db.Workouts.FindAsync(id);
    if (workout is null) return Results.NotFound();
    workout.ActivityType = updated.ActivityType;
    workout.DurationMinutes = updated.DurationMinutes;
    workout.DistanceKm = updated.DistanceKm;
    workout.CaloriesBurned = updated.CaloriesBurned;
    workout.WorkoutDate = updated.WorkoutDate;
    workout.Notes = updated.Notes;
    await db.SaveChangesAsync();
    return Results.Ok(workout);
});

app.MapDelete("/workouts/{id}", async (int id, FitnessDbContext db) =>
{
    var workout = await db.Workouts.FindAsync(id);
    if (workout is null) return Results.NotFound();
    db.Workouts.Remove(workout);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();

public class Workout
{
    public int WorkoutId { get; set; }
    public string ActivityType { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public double DistanceKm { get; set; }
    public int CaloriesBurned { get; set; }
    public DateTime WorkoutDate { get; set; } = DateTime.Now;
    public string? Notes { get; set; }
}

public class FitnessDbContext : DbContext
{
    public FitnessDbContext(DbContextOptions<FitnessDbContext> options) : base(options) { }
    public DbSet<Workout> Workouts => Set<Workout>();
}