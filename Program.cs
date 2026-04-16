using MedicalSupplies.Api.Models;
using MedicalSupplies.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Display environment info
Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");
Console.WriteLine($"Application: {builder.Environment.ApplicationName}");

// Register services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<SupplyService>();

// Configure AppSettings
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

var app = builder.Build();

// Middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthorization();

// === REQUIRED ENDPOINTS ===
// 1. Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));

// 2. Root endpoint (alternative)
app.MapGet("/", () => Results.Ok(new { message = "Medical Supplies API is running" }));

// 3. Environment endpoint
app.MapGet("/env", () => Results.Ok(new
{
    Environment = app.Environment.EnvironmentName,
    ApplicationName = app.Environment.ApplicationName
}));

// 4. Configuration endpoint
app.MapGet("/config", (IConfiguration config) => Results.Ok(new
{
    AppName = config["AppSettings:AppName"],
    BaseUrl = config["AppSettings:BaseUrl"],
    Environment = app.Environment.EnvironmentName
}));

// Map controller routes (api/supplies, api/supplies/stats)
app.MapControllers();

app.Run();