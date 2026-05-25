using BSAC_dive_companion.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// These services are available via dependency injection.
builder.Services.AddControllers();
// Add OpenAPI/Swagger support for interactive API documentation.
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register application services.
// DiveSuitabilityService is created per request, while DiveSiteService is shared.
builder.Services.AddScoped<DiveSuitabilityService>();
builder.Services.AddSingleton<DiveSiteService>();

// Configure CORS to allow requests from the React development server.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactDevClient", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Enable API documentation only in development.
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Apply CORS policy for the React front-end.
app.UseCors("AllowReactDevClient");

app.UseAuthorization();

// Route incoming HTTP requests to controller actions.
app.MapControllers();

app.Run();
