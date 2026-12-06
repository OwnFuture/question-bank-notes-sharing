using System.Text;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using QuestionBank.Api.Common.Auth;
using QuestionBank.Api.Common.Errors;
using QuestionBank.Api.Common.Time;
using QuestionBank.Api.Common.Validation;
using QuestionBank.Api.Domain.Entities;
using QuestionBank.Api.Features.Admin;
using QuestionBank.Api.Features.Auth;
using QuestionBank.Api.Features.Catalog;
using QuestionBank.Api.Features.Downloads;
using QuestionBank.Api.Features.Follows;
using QuestionBank.Api.Features.Moderation;
using QuestionBank.Api.Features.Notifications;
using QuestionBank.Api.Features.Resources;
using QuestionBank.Api.Features.Votes;
using QuestionBank.Api.Infrastructure.Caching;
using QuestionBank.Api.Infrastructure.Persistence;
using QuestionBank.Api.Infrastructure.Persistence.Seed;
using QuestionBank.Api.Infrastructure.Storage;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// ---------- Upload size (SRS 8.4: 20 MB) ----------
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 21 * 1024 * 1024);

// ---------- Controllers, JSON, validation ----------
builder.Services
    .AddControllers(o => o.Filters.Add<ValidationFilter>())
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// ---------- Infrastructure ----------
builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(config.GetConnectionString("Postgres")));
builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(config.GetConnectionString("Redis")!));
builder.Services.AddSingleton<ICacheService, RedisCacheService>();
builder.Services.Configure<StorageOptions>(config.GetSection(StorageOptions.SectionName));
builder.Services.AddSingleton<IFileStorage, LocalFileStorage>();
builder.Services.AddSingleton<IClock, SystemClock>();

// ---------- Auth ----------
builder.Services.Configure<JwtOptions>(config.GetSection(JwtOptions.SectionName));
var jwt = config.GetSection(JwtOptions.SectionName).Get<JwtOptions>()!;
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddSingleton<ITokenService, JwtTokenService>();

// ---------- Features (one block per slice) ----------
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<ResourceService>();
builder.Services.AddScoped<IModerationService, ModerationService>();
builder.Services.AddScoped<AdminService>();
builder.Services.AddScoped<DownloadService>();
builder.Services.AddScoped<VoteService>();
builder.Services.AddScoped<FollowService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<ResourceNotifier>();

// ---------- CORS ----------
const string CorsPolicy = "web";
builder.Services.AddCors(o => o.AddPolicy(CorsPolicy, p => p
    .WithOrigins(config.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()
    .WithExposedHeaders("Content-Disposition")));

// ---------- Swagger ----------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Question Bank & Notes Sharing API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste the token from POST /api/v1/auth/login"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    await using var scope = app.Services.CreateAsyncScope();
    var sp = scope.ServiceProvider;
    var db = sp.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    if (config.GetValue<bool>("Seed:Enabled"))
    {
        await DbSeeder.SeedAsync(db,
            sp.GetRequiredService<IPasswordHasher<User>>(),
            sp.GetRequiredService<IFileStorage>(),
            sp.GetRequiredService<IClock>(),
            config.GetValue("Seed:StudentCount", 200),
            config.GetValue("Seed:ResourceCount", 150));
    }
}

app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program;
