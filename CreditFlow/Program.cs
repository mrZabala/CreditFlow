using CreditFlow.BussinesLogic.Configurations.DependencyInjection;
using CreditFlow.DataAccess;
using CreditFlow.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar Serilog leyendo desde appsettings.json
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

try
{
    Log.Information("Iniciando CreditFlow Web API...");

    var jwtKey = builder.Configuration["Jwt:Key"];
    if (string.IsNullOrWhiteSpace(jwtKey))
        throw new InvalidOperationException("Debe configurarse Jwt:Key en appsettings.json.");

    // 2. Controladores y Filtro Global de Excepciones
    builder.Services.AddControllers(options =>
    {
        options.Filters.Add<GlobalExceptionFilterAttribute>();
    });
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "CreditFlow API",
            Version = "v1",
            Description = "API de gestión crediticia de CreditFlow."
        });
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Introduzca el token JWT con el formato: Bearer {token}."
        });
        options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
    });

    // 3. Inyección de Dependencias (Repositorios, Servicios, AutoMapper, DbContext)
    builder.Services.RegisterDependencies(builder.Configuration);
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddHealthChecks();

    // 4. Autenticación JWT
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(1)
            };
        });

    builder.Services.AddAuthorization();

    // 5. CORS abierto para desarrollo / frontend
    builder.Services.AddCors(o => o.AddPolicy("EveryOne", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    }));

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "CreditFlow API v1");
            options.RoutePrefix = "swagger";
        });
    }

    // 7. Seeder inicial de Roles y Usuario Admin
    if (builder.Configuration.GetValue<bool>("Seed:Enabled"))
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<CreditFlowDbContext>();
        await DatabaseSeeder.SeedAsync(context, builder.Configuration["Seed:AdminPassword"]);
    }

    // 8. Pipeline HTTP
    app.MapHealthChecks("/hc");
    app.MapGet("/", () => Results.Ok(new { service = "CreditFlow API", status = "ok" }));

    app.UseSerilogRequestLogging();
    app.UseHttpsRedirection();
    app.UseCors("EveryOne");
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "CreditFlow API falló inesperadamente al iniciar.");
}
finally
{
    Log.CloseAndFlush();
}