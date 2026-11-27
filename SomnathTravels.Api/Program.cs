using Microsoft.EntityFrameworkCore;
using SomnathTravels.Api.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

// Configure EF Core with SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure SMTP Settings and Email Service
builder.Services.Configure<SomnathTravels.Api.Models.SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));
builder.Services.AddScoped<SomnathTravels.Api.Services.IEmailService, SomnathTravels.Api.Services.EmailService>();

builder.Services.Configure<SomnathTravels.Api.Models.TwilioSettings>(builder.Configuration.GetSection("TwilioSettings"));
builder.Services.AddHttpClient<SomnathTravels.Api.Services.ITwilioService, SomnathTravels.Api.Services.TwilioService>();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// Configure Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

var app = builder.Build();

// Always enable Swagger so API documentation is available in both Development and Production (e.g. Somee)


app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Shree Tours & Travels API v1");
    c.RoutePrefix = "swagger";
});

// Root endpoint to prevent 404 on visiting the base URL
app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTime.UtcNow }));

// Enable CORS first so preflight OPTIONS requests are handled immediately
app.UseCors("AllowAll");

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/db-check", async (AppDbContext db) =>
{
    try
    {
        bool connected = await db.Database.CanConnectAsync();

        if (!connected)
        {
            return Results.Json(new
            {
                Success = false,
                Message = "Cannot connect to SQL Server"
            }, statusCode: 500);
        }

        var cars = await db.Cars.CountAsync();
        var bookings = await db.Bookings.CountAsync();

        return Results.Ok(new
        {
            Success = true,
            DatabaseConnected = true,
            CarsCount = cars,
            BookingsCount = bookings
        });
    }
    catch (Exception ex)
    {
        return Results.Json(new
        {
            Success = false,
            Error = ex.GetBaseException().Message,
            ExceptionType = ex.GetBaseException().GetType().Name
        }, statusCode: 500);
    }
});

app.Run();
