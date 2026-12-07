using VacancyOverview.Api.Errors;
using VacancyOverview.Application;
using VacancyOverview.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
        options.InvalidModelStateResponseFactory = UnreadableRequestBodyResponse.Create);
// The Visitor page (ADR 0004).
builder.Services.AddRazorPages();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainValidationExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

var app = builder.Build();

app.Services.MigrateDatabase();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "VacancyOverview API v1"));
}

app.MapControllers();
app.MapRazorPages();

app.Run();

public partial class Program;
