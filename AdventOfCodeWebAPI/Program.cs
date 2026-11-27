using AdventOfCodeWebAPI.Formatters;
using AdventOfCodeWebAPI.Solvers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.InputFormatters.Insert(0, new TextPlainInputFormatter());
});

// Solvers are discovered at runtime from the Year*.dll assemblies in the "solvers" folder (see appsettings.json).
builder.Services.AddSolversFromDirectory(builder.Configuration);

// Let the browser frontends listed in appsettings.json ("Cors:AllowedOrigins") call this API.
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Load the solvers now so missing or duplicate solvers show up at startup, not on the first request.
app.Services.GetRequiredService<SolverRegistry>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.MapControllers();

app.Run();
