using Microsoft.EntityFrameworkCore;
using VacatureOverview.Api.Contracts;
using VacatureOverview.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new TrimmingStringConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<VacatureDbContext>(options =>
    options.UseSqlite(SqliteDatabase.ResolveConnectionString(
        builder.Configuration.GetConnectionString("Vacatures"), builder.Environment.ContentRootPath)));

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
