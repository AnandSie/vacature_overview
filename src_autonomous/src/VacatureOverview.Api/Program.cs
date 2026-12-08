using Microsoft.EntityFrameworkCore;
using VacatureOverview.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<VacatureDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Vacatures")));

var app = builder.Build();

if (app.Configuration.GetValue("Database:MigrateOnStartup", true))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<VacatureDbContext>().Database.Migrate();
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();

/// <summary>Entry point, exposed for integration tests.</summary>
public partial class Program;
