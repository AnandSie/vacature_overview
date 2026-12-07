using NSwag.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUi(settings =>
    {
        settings.Path = "/swagger/ui";
        settings.SwaggerRoutes.Add(new SwaggerUiRoute("API v1", "/openapi/v1.json"));
    });
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();


