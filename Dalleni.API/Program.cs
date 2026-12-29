using Dalleni.API.Hubs;
using Dalleni.API.Services.Notifications;
using Dalleni.Application.Features.Authantications.SignUp;
using Dalleni.Application.Services.Notifications;
using Dalleni.Application.Validators.Users;
using Dalleni.Domin.Interfaces.Handlers;
using Dalleni.Domin.ResponsePattern;
using Dalleni.Infrasstructure;
using Dalleni.Infrasstructure.Handlers;
using FluentValidation;
using FluentValidation.AspNetCore;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Threading.RateLimiting;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);



// Load configuration with environment support
builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Log which environment we're running in
Console.WriteLine($"🌍 Running in {builder.Environment.EnvironmentName} environment");


builder.Services.AddSingleton<IResponseHandler, ResponseHandler>();
builder.Services.AddScoped<INotificationRealtimeService,NotificationRealtimeService>();

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors.Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Invalid value." : e.ErrorMessage).ToList());

            return new BadRequestObjectResult(new Response<object>
            {
                StatusCode = System.Net.HttpStatusCode.BadRequest,
                Succeeded = false,
                Message = "Validation failed.",
                ErrorsBag = errors
            });
        };
    });
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<SignUpRequestValidator>();
builder.Services.AddEndpointsApiExplorer();

#region --------------------------- Swagger_Gn ---------------------------------
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Dalleni Community App ", Version = "v1" });
    c.EnableAnnotations();

    c.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme (Example: 'Bearer 12345abcdef')",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = JwtBearerDefaults.AuthenticationScheme

    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                     {
                     new OpenApiSecurityScheme
                     {
                         Reference = new OpenApiReference
                         {
                             Type = ReferenceType.SecurityScheme,
                             Id = JwtBearerDefaults.AuthenticationScheme
                         }
                     },
                     Array.Empty<string>()
                     }
                   });
});
#endregion

#region ------------------------ AllowCORS ------------------------------
var cors = "_DefaultCors";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: cors, policy =>
    {
        policy.AllowAnyHeader();
        policy.AllowAnyMethod();
        policy.AllowAnyOrigin();
    });
});

// var cors = "_DefaultCors";

// builder.Services.AddCors(options =>
// {
//     options.AddPolicy(cors, policy =>
//     {
//         policy
//             .WithOrigins("http://localhost:5500")
//             .AllowAnyHeader()
//             .AllowAnyMethod()
//             .AllowCredentials();
//     });
// });
#endregion

#region --------------------- configure JSON enum serialization globally --------------


// builder.Services
//     .AddControllers()
//     .AddJsonOptions(options =>
//     {
//         options.JsonSerializerOptions.Converters.Add(
//             new JsonStringEnumConverter());
//     });
#endregion

#region  -------------- Hangfire --------------------
builder.Services.AddHangfire(configuration =>
{
    configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(
            builder.Configuration.GetConnectionString("Local"),
            new SqlServerStorageOptions
            {
                CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                QueuePollInterval = TimeSpan.Zero,
                UseRecommendedIsolationLevel = true,
                DisableGlobalLocks = true
            });
});
builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = 5;
});
#endregion

#region ------------------------- Logging Configuration -----------------------
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.log", rollingInterval: RollingInterval.Day,
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}"));
#endregion

#region -------------------- Rate Limiting --------------------
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("DefaultPolicy", limiterOptions =>
    {
        limiterOptions.PermitLimit = 100;
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit = 0;
    });

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Per client address; sign-in and code endpoints are much stricter.
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
    {
        var client = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var isAuth = context.Request.Path.StartsWithSegments("/api/auth");
        return RateLimitPartition.GetFixedWindowLimiter(
            $"{isAuth}:{client}",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = isAuth ? 15 : 200,
                Window = TimeSpan.FromMinutes(1)
            });
    });
});
#endregion



#region -------------------- API Versioning --------------------
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

builder.Services.AddVersionedApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});
#endregion

//builder.Services.AddOpenApi();
builder.Services.AddInfrastructureDependencies(builder.Configuration);

#region ---------------------- MediatR Registration ----------------------
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(SignUpCommand).Assembly);
});
#endregion

#region  ------------------SignalR Registration ----------------------
builder.Services.AddSignalR();
#endregion

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors(cors);

app.UseMiddleware<Dalleni.API.Middlewares.ErrorHandlerMiddleware>();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

#region -------------------- HUBS --------------------
app.MapHub<NotificationHub>("/hubs/notifications");
#endregion

app.UseHangfireDashboard("/hangfire");

app.MapControllers();

app.Run();