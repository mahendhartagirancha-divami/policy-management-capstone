using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddScoped<CapstoneProject.Services.IPolicyService, CapstoneProject.Services.PolicyService>();
builder.Services.AddScoped<CapstoneProject.Repositories.IPolicyRepository, CapstoneProject.Repositories.PolicyRepository>();
builder.Services.AddScoped<CapstoneProject.Services.IUserService, CapstoneProject.Services.UserService>();
builder.Services.AddScoped<CapstoneProject.Repositories.IUserRepository, CapstoneProject.Repositories.UserRepository>();
builder.Services.AddScoped<CapstoneProject.Services.IAuthService, CapstoneProject.Services.AuthService>();
builder.Services.AddScoped<CapstoneProject.Services.IPolicyEnrollmentService, CapstoneProject.Services.PolicyEnrollmentService>();
builder.Services.AddScoped<CapstoneProject.Repositories.IPolicyEnrollmentRepository, CapstoneProject.Repositories.PolicyEnrollmentRepository>();
builder.Services.AddScoped<CapstoneProject.GlobalFilters.GlobalResponseFilter>();
builder.Services.AddScoped<CapstoneProject.Filters.GlobalTimeActionFilter>();
builder.Services.AddScoped<CapstoneProject.Filters.GlobalExceptionFilter>();
builder.Services.AddDbContext<CapstoneProject.Data.CapstoneDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("CapstoneDatabase");
    options.UseNpgsql(connectionString);
});

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!))
    };

    options.Events = new JwtBearerEvents
    {
        OnChallenge = context =>
        {
            context.HandleResponse();
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";
            
            var errorResponse = new
            {
                statusCode = 401,
                errorCode = "UNAUTHORIZED",
                message = "You must be authenticated to access this resource.",
                traceId = context.HttpContext.TraceIdentifier,
                timestamp = DateTime.UtcNow
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
        },
        OnForbidden = context =>
        {
            context.Response.StatusCode = 403;
            context.Response.ContentType = "application/json";
            
            var errorResponse = new
            {
                statusCode = 403,
                errorCode = "FORBIDDEN",
                message = "You do not have authorized permission.",
                traceId = context.HttpContext.TraceIdentifier,
                timestamp = DateTime.UtcNow
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
        }
    };
});

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            new string[] {}
        }
    });
});

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
