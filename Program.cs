using CrazyMusicians.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers()
    .AddNewtonsoftJson(); // For PATCH operations

// Add custom services
builder.Services.AddSingleton<IMusicianService, MusicianService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Crazy Musicians API", Version = "v1" });
    c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "CrazyMusicians.xml"), includeControllerXmlComments: true);
});

// Configure CORS if needed
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Crazy Musicians API V1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    });
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

// Configure routing with conventional routing pattern (Galactic Tour style)
app.MapControllers();

// Custom route configuration for additional flexibility
app.MapControllerRoute(
    name: "default",
    pattern: "api/{controller=Musicians}/{action=GetAllMusicians}/{id?}");

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTime.UtcNow }));

// Welcome endpoint
app.MapGet("/", () => Results.Ok(new { 
    message = "Welcome to Crazy Musicians API!", 
    documentation = "/swagger",
    endpoints = new {
        getAllMusicians = "GET /api/musicians",
        getMusicianById = "GET /api/musicians/{id}",
        searchMusicians = "GET /api/musicians/search?searchTerm={term}",
        getMusiciansByProfession = "GET /api/musicians/profession/{profession}",
        getRandomMusician = "GET /api/musicians/random",
        createMusician = "POST /api/musicians",
        updateMusician = "PUT /api/musicians/{id}",
        patchMusician = "PATCH /api/musicians/{id}",
        deleteMusician = "DELETE /api/musicians/{id}"
    }
}));

app.Run();
