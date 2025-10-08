using Application.Helper;
using Application.Mapping;
using Application.Services;
using Infrastructure.Middleware;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
using Serilog;
using Serilog.Sinks.Datadog.Logs;
using System.Collections;
using Jogo_Microservice.Configurations;
using Jogo_Microservice.Endpoints;
using Jogo_Microservice.Middleware;
using Domain.Repository;
using Nest;
using Elasticsearch.Net;
using Application.Configurations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddAutoMapper(typeof(MappingProfile));
var enviroment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT").Split()[0] ?? "Development";
var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{enviroment}.json", optional: true)
    .Build();

# region Datadog

var datadogConfig = new DatadogConfig();
configuration.GetSection("Datadog").Bind(datadogConfig);
var logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.DatadogLogs(
        apiKey: datadogConfig.ApiKey,
        source: datadogConfig.Source,
        service: datadogConfig.Service,
        host: datadogConfig.Host,
        configuration: new DatadogConfiguration()
        {
            Url = "https://http-intake.logs.us3.datadoghq.com",
            UseSSL = true
        })
    .CreateLogger();

Log.Logger = logger;
builder.Host.UseSerilog();
# endregion

# region HTTPRequestConfig

builder.Services.AddSingleton(sp =>
{
    var httpConfig = new HttpConfig();
    configuration.GetSection("HTTPConfig").Bind(httpConfig);
    return httpConfig;
});
# endregion

# region ElasticSearch
var elasticUrl = builder.Configuration["Elasticsearch:Url"];    
var apiKey = builder.Configuration["Elasticsearch:ApiKey"];

var connectionPool = new SingleNodeConnectionPool(new Uri(elasticUrl));
var connectionSettings = new ConnectionSettings(connectionPool)
    .DefaultIndex("jogos")
    .ApiKeyAuthentication(new ApiKeyAuthenticationCredentials(apiKey))
    .EnableHttpCompression(); 

builder.Services.AddSingleton(new ElasticClient(connectionSettings));
builder.Services.AddScoped<JogoElasticSearchService>();
builder.Services.AddScoped<UserJogoElasticSearchService>();
# endregion

#region injeção de dependência
builder.Services.AddScoped<IJogoRepository, JogoRepository>();
builder.Services.AddScoped<JogoService>();
builder.Services.AddScoped<IUserJogoRepository, UserJogoRepository>();
builder.Services.AddScoped<UserJogoService>();
builder.Services.AddScoped<HttpHelperService>();
builder.Services.AddTransient<ICorrelationIdGenerator, CorrelationIdGenerator>();
builder.Services.AddTransient(typeof(BaseLogger<>));
#endregion

#region Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Informe o token JWT no formato: Bearer {seu_token}"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
builder.Services.AddSwaggerDocumentation();
builder.Services.AddControllers().AddJsonOptions(x =>
{
    x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});
#endregion

#region JWT

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]))
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Administrador", policy => policy.RequireRole("Administrador"));
});

builder.Services.AddControllers();

#endregion

# region EF 

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(configuration.GetConnectionString("ConnectionString"));
}, ServiceLifetime.Scoped);
#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

#region Map endpoints
app.MapJogoEndpoint();
app.MapUserJogoEndpoint();
app.MapGet("/health", () => {
    Log.Information("Jogo Service está online.");
    return Results.Ok("Jogo Service está online.");
});
#endregion

#region Middleware
app.UseCorrelationMiddleware();
app.UseGlobalErrorHandlingMiddleware();
#endregion

app.Run();