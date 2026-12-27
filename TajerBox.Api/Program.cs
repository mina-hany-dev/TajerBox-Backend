<<<<<<< Updated upstream
using TajerBox.Application;
using TajerBox.Infrastructure;
=======
>>>>>>> Stashed changes

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// OpenAPI
builder.Services.AddOpenApi();

<<<<<<< Updated upstream
// Layers, innermost first: the application layer, then the infrastructure behind its interfaces.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
=======
// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
>>>>>>> Stashed changes

var app = builder.Build();

// OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
