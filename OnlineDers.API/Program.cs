using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OnlineDers.Business.Interfaces;
using OnlineDers.Business.Services;
using OnlineDers.Common.Options;
using OnlineDers.Data;
using OnlineDers.Data.UnitOfWork;
using System.Text;
using OnlineDers.API.Middleware;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Options;
using OnlineDers.Data.Seed;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Serilog;
using Serilog.Context;
using Microsoft.AspNetCore.HttpsPolicy;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);
var env = builder.Environment;

// Serilog
builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration));

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var problemDetails = new ValidationProblemDetails(context.ModelState)
            {
                Type = "https://datatracker.ietf.org/doc/html/rfc7807",
                Title = "Validation failed",
                Status = StatusCodes.Status400BadRequest,
                Detail = "One or more fields are invalid.",
                Instance = context.HttpContext.Request.Path
            };
            problemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
            return new BadRequestObjectResult(problemDetails);
        };
    });

builder.Services
    .AddFluentValidationAutoValidation()
    .AddFluentValidationClientsideAdapters();

builder.Services.AddValidatorsFromAssemblyContaining<OnlineDers.API.Validators.RegisterRequestDtoValidator>();

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = ctx =>
    {
        ctx.ProblemDetails.Type ??= "https://datatracker.ietf.org/doc/html/rfc7807";
        ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;
        ctx.ProblemDetails.Instance = ctx.HttpContext.Request.Path;

        if (ctx.ProblemDetails.Status == StatusCodes.Status400BadRequest)
        {
            ctx.ProblemDetails.Title ??= "Validation failed";
            ctx.ProblemDetails.Detail ??= "One or more fields are invalid.";
        }
        else if (ctx.ProblemDetails.Status == StatusCodes.Status404NotFound)
        {
            ctx.ProblemDetails.Title ??= "Not Found";
            ctx.ProblemDetails.Detail ??= "The requested resource was not found.";
        }
        else if (ctx.ProblemDetails.Status >= 500)
        {
            ctx.ProblemDetails.Title ??= "Internal Server Error";
            ctx.ProblemDetails.Detail ??= "An unexpected error occurred.";
        }
    };
});

var dbProvider = builder.Configuration["Database:Provider"]
    ?? Environment.GetEnvironmentVariable("DB_PROVIDER");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (string.Equals(dbProvider, "sqlite", StringComparison.OrdinalIgnoreCase))
    {
        var sqliteCs = builder.Configuration.GetConnectionString("SqliteConnection")
            ?? Environment.GetEnvironmentVariable("CONNECTIONSTRINGS__SQLITECONNECTION")
            ?? "Data Source=online-ders-ci.db";
        options.UseSqlite(sqliteCs);
    }
    else
    {
        var sqlServerCs = builder.Configuration.GetConnectionString("DefaultConnection");
        options.UseSqlServer(sqlServerCs);
    }
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(OnlineDers.Data.Repositories.IGenericRepository<>), typeof(OnlineDers.Data.Repositories.GenericRepository<>));
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ILessonService, LessonService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
builder.Services.AddScoped<ISubmissionService, SubmissionService>();
builder.Services.AddScoped<IQuizQuestionService, QuizQuestionService>();
builder.Services.AddScoped<IQuizAnswerService, QuizAnswerService>();
builder.Services.AddScoped<ICourseCommentService, CourseCommentService>();
builder.Services.AddScoped<IUserAdminService, UserAdminService>();
builder.Services.AddScoped<IUserSelfService, UserSelfService>();
builder.Services.AddScoped<IRoleService, RoleService>();

builder.Services.AddAutoMapper(typeof(Program), typeof(OnlineDers.API.Mapping.AppMappingProfile));

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
var keyString = string.IsNullOrWhiteSpace(jwtOptions.Key)
    ? (builder.Configuration["Jwt:Secret"] ?? string.Empty)
    : jwtOptions.Key;
var key = Encoding.UTF8.GetBytes(keyString);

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
        ValidIssuer = jwtOptions.Issuer,
        ValidAudience = jwtOptions.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        NameClaimType = JwtRegisteredClaimNames.Sub,
        RoleClaimType = ClaimTypes.Role
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("InstructorOnly", policy => policy.RequireRole("Eğitmen"));
    options.AddPolicy("StudentOnly", policy => policy.RequireRole("Öğrenci"));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "OnlineDers API", Version = "v1" });
    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Bearer token"
    };
    c.AddSecurityDefinition("Bearer", securityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securityScheme, new string[] {} }
    });
});

if (env.IsDevelopment())
{
    var origins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
    builder.Services.AddCors(o =>
    {
        o.AddPolicy("DevCors", p => p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod());
    });
}

// Health checks registration
builder.Services.AddHealthChecks();

// HSTS options (if enabled later)
var hstsDays = builder.Configuration.GetValue<int>("Security:HstsMaxAgeDays");
builder.Services.AddHsts(options =>
{
    if (hstsDays > 0) options.MaxAge = TimeSpan.FromDays(hstsDays);
});

// RateLimit configuration
var rlSection = builder.Configuration.GetSection("RateLimit");
var rlEnabled = rlSection.GetValue<bool>("Enabled", true);
var rlLoginPerMinute = rlSection.GetValue<int>("LoginPerMinute", 5);
var rlRegisterPer10 = rlSection.GetValue<int>("RegisterPer10Minutes", 3);
var rlTrustProxy = rlSection.GetValue<bool>("TrustProxy", false);

if (rlTrustProxy)
{
    builder.Services.Configure<ForwardedHeadersOptions>(opts =>
    {
        opts.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    });
}

if (rlEnabled)
{
    builder.Services.AddRateLimiter(options =>
    {
        options.OnRejected = async (ctx, token) =>
        {
            var http = ctx.HttpContext;
            var traceId = http.TraceIdentifier;
            if (ctx.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            {
                if (retryAfter is TimeSpan deltaTs)
                    http.Response.Headers["Retry-After"] = ((int)deltaTs.TotalSeconds).ToString();
            }
            Log.Warning("Rate limit hit for {Path} from {Ip} ({TraceId})",
                http.Request.Path,
                http.Connection?.RemoteIpAddress?.ToString() ?? "unknown",
                traceId);
            http.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            var problem = new
            {
                type = "about:blank",
                title = "Too Many Requests",
                status = 429,
                detail = "You have sent too many requests. Please wait and try again.",
                instance = http.Request.Path.ToString(),
                traceId
            };
            http.Response.ContentType = "application/problem+json; charset=utf-8";
            await http.Response.WriteAsJsonAsync(problem, cancellationToken: token);
        };

        static string IpKey(HttpContext http) => http.Connection?.RemoteIpAddress?.ToString() ?? "unknown";

        options.AddPolicy("AuthLoginIp", http =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: IpKey(http),
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    AutoReplenishment = true,
                    PermitLimit = rlLoginPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                }));

        options.AddPolicy("AuthRegisterIp", http =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: IpKey(http),
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    AutoReplenishment = true,
                    PermitLimit = rlRegisterPer10,
                    Window = TimeSpan.FromMinutes(10),
                    QueueLimit = 0,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                }));
    });
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// EF migrate always; Seed only Development
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    if (env.IsDevelopment())
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DataSeeder");
        await DataSeeder.RunAsync(db, logger);
    }
}

app.UseRouting();
if (env.IsDevelopment()) app.UseCors("DevCors");

// Security: HTTPS/HSTS
var forceHttps = builder.Configuration.GetValue<bool>("Security:ForceHttps");
// duplicate definition removed
if (forceHttps)
{
    app.UseHttpsRedirection();
    app.UseHsts();
}

// Serilog request logging with TraceId enrich
app.Use(async (ctx, next) =>
{
    using (LogContext.PushProperty("TraceId", ctx.TraceIdentifier))
    {
        await next();
    }
});
app.UseSerilogRequestLogging(options =>
{
    options.EnrichDiagnosticContext = (diag, http) =>
    {
        diag.Set("TraceId", http.TraceIdentifier);
    };
});
if (rlTrustProxy)
    app.UseForwardedHeaders();
if (rlEnabled)
    app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Static files in Production if ServeSpa=true
var serveSpa = builder.Configuration.GetValue<bool>("ServeSpa");
if (env.IsProduction() && serveSpa)
{
    app.UseDefaultFiles();
    app.UseStaticFiles();
}
app.MapControllers();

// Health checks
app.MapHealthChecks("/health");

// SPA fallback after endpoints
if (env.IsProduction() && serveSpa)
{
    app.MapFallbackToFile("index.html");
}

app.Run();
