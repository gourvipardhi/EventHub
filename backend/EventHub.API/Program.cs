using EventHub.API.Services.BackgroundServices;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using EventHub.API.Data;
using EventHub.API.Models;
using EventHub.API.Services.Interfaces;
using EventHub.API.Services.Implementations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Configuration
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "DefaultConnection not found.");

builder.Services.AddDbContext<EventHubDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. ASP.NET Core Identity Configuration
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<EventHubDbContext>()
.AddDefaultTokenProviders();

// 3. Register Authentication Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddHostedService<EventReminderService>();

// 4. JWT Configuration
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "JWT signing key is not configured.");

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "JWT signing key must be at least 32 bytes.");
}

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? "EventHub";

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? "EventHubUsers";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultForbidScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)),

        ValidAlgorithms = new[]
        {
            SecurityAlgorithms.HmacSha256
        },

        NameClaimType = ClaimTypes.NameIdentifier,
        RoleClaimType = ClaimTypes.Role,
        ClockSkew = TimeSpan.Zero
    };

    // Validate active account and current user role
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var userManager = context.HttpContext
                .RequestServices
                .GetRequiredService<UserManager<ApplicationUser>>();

            var userId = context.Principal?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                context.Fail("Invalid user token.");
                return;
            }

            var user = await userManager.FindByIdAsync(userId);

            if (user == null || !user.IsActive)
            {
                context.Fail(
                    "Account is inactive or unavailable.");
                return;
            }

            var roles = await userManager.GetRolesAsync(user);

            var tokenRole = context.Principal?
                .FindFirstValue(ClaimTypes.Role);
    if (tokenRole == null ||
    roles.Count != 1 ||
    !roles.Contains(tokenRole) ||
    tokenRole is not ("SuperAdmin" or "Organiser" or "Participant"))
{
    context.Fail(
        "User role has changed. Please log in again.");
    return;
}

var tokenStamp = context.Principal?
    .FindFirstValue("security_stamp");

var currentStamp = await userManager
    .GetSecurityStampAsync(user);

if (string.IsNullOrEmpty(tokenStamp) ||
    string.IsNullOrEmpty(currentStamp))
{
    context.Fail("Invalid account security.");
    return;
}

var currentStampHash = Convert.ToHexString(
    SHA256.HashData(
        Encoding.UTF8.GetBytes(currentStamp)));

if (!string.Equals(
    tokenStamp,
    currentStampHash,
    StringComparison.Ordinal))
{
    context.Fail(
        "Account security has changed. Please log in again.");
    return;
}

        }
    };
});

builder.Services.AddAuthorization();

// 5. Controllers and Swagger Configuration
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EventHub API",
        Version = "v1",
        Description =
            "Event Management System API for XYZ Events Pvt Ltd"
    });

    // Enable JWT Authorization in Swagger
    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter your JWT access token."
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
});

// 6. CORS Configuration for React Frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// 7. Seed Database Roles and Initial Data
await DbInitializer.SeedAsync(app.Services);

// 8. Configure HTTP Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "EventHub API v1");

        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapFallback("/api/{**path}", () => Results.NotFound());
app.MapFallbackToFile("index.html");

app.Run();

