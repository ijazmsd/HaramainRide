using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using HaramainRide.Application.Common;
using HaramainRide.Infrastructure;
using HaramainRide.Infrastructure.Identity;
using HaramainRide.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

var database = Environment.GetEnvironmentVariable("DATABASE_CONNECTION_STRING");
var jwt = Environment.GetEnvironmentVariable("JWT_SECRET");
var adminEmail = Environment.GetEnvironmentVariable("ADMIN_EMAIL");
var adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD");
var whatsApp = Environment.GetEnvironmentVariable("WHATSAPP_NUMBER");
if (!string.IsNullOrWhiteSpace(database)) builder.Configuration["ConnectionStrings:Default"] = database;
if (!string.IsNullOrWhiteSpace(jwt)) builder.Configuration["Jwt:SigningKey"] = jwt;
if (!string.IsNullOrWhiteSpace(adminEmail)) builder.Configuration["Admin:Email"] = adminEmail;
if (!string.IsNullOrWhiteSpace(adminPassword)) builder.Configuration["Admin:Password"] = adminPassword;
if (!string.IsNullOrWhiteSpace(whatsApp)) builder.Configuration["WhatsApp:Number"] = whatsApp;

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration).WriteTo.Console());

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", httpContext => RateLimitPartition.GetFixedWindowLimiter(
        httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});

var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:4200"];
builder.Services.AddCors(options => options.AddPolicy("client", policy =>
    policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseExceptionHandler(handler => handler.Run(async context =>
{
    var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    var status = error is AppException appException ? appException.StatusCode : StatusCodes.Status500InternalServerError;
    var message = status == StatusCodes.Status500InternalServerError && !app.Environment.IsDevelopment()
        ? "The request could not be completed."
        : error?.Message ?? "The request could not be completed.";
    context.Response.StatusCode = status;
    context.Response.ContentType = "application/json";
    await context.Response.WriteAsJsonAsync(new { title = message, status });
}));

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.UseCors("client");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

if (app.Configuration.GetValue("ApplyMigrationsOnStartup", false))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(
        db,
        scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>(),
        scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(),
        app.Configuration);
}

app.Run();
