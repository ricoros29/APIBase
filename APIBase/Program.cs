using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Middlewares;
using Models;
using Models.UnitOfWork;
using System.IO.Compression;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(o => o.Filters.Add(new ProducesAttribute("application/json")))
    .AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddDbContext<ApplicationContext>(options => 
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")//,
            //sqlOptions => sqlOptions.EnableRetryOnFailure(
            //    maxRetryCount: 5,                           // Maximum number of retry attempts
            //    maxRetryDelay: TimeSpan.FromSeconds(30),    // Maximum delay between retries
            //    errorNumbersToAdd: null                     // Additional SQL error codes to handle
            // )
            ));

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
//builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
//builder.Services.AddScoped<IRepositoryStudent, RepositoryStudent>();


//Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API Base", Version = "v1" }); 
    c.EnableAnnotations();
});

//Configurar Token
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
   .AddJwtBearer(opciones => opciones.TokenValidationParameters = new TokenValidationParameters
   {
       ValidateIssuer = true,
       ValidateAudience = true,
       ValidateLifetime = true,
       ValidateIssuerSigningKey = true,
       IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSecretKey"] ?? throw new InvalidOperationException("JwtSecretKey Not Found."))),
       ValidIssuer = builder.Configuration["JwtIssuer"],
       ValidAudience = builder.Configuration["JwtAudience"],
       ClockSkew = TimeSpan.Zero
   }
   );

//Configurar autorización basada en Claims
builder.Services.AddAuthorization(opciones =>
{
    ////Roles
    opciones.AddPolicy("RequireAdministratorRole",
        politica => politica.RequireRole("Administrator"));

    //Claims
    //opciones.AddPolicy("RequiredPermissionUser",
    //    politica => politica.RequireClaim("Permiso", "UsuarioCrear", "UsuarioConsultar", "UsuarioActualizar", "UsuarioBloquear"));

    string[] PermisionUser = { "UsuarioCrear", "UsuarioConsultar", "UsuarioActualizar", "UsuarioBloquear" };

    opciones.AddPolicy("AdministrarUsuarios", policy =>
        policy.RequireAssertion(context =>
            context.User.HasClaim(c =>
                (c.Type == "role" && c.Value == "Administrator" ||
                 c.Type == "Permiso" && PermisionUser.Contains(c.Value)))));
});

//Versionamiento por URL
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = ApiVersionReader.Combine(new UrlSegmentApiVersionReader());
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});


//Configurar CORS
string[]? urls;

if (builder.Configuration["CorsOrigins"] != null)
    urls = builder.Configuration["CorsOrigins"]?.Split(';', StringSplitOptions.RemoveEmptyEntries);
else
    throw new InvalidOperationException("CorsOrigins Not Found.");

builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy(name: "CorsPolicy", builder =>
    {
        builder
        .WithOrigins(urls ?? [])
        .WithMethods("GET", "POST", "PUT", "OPTIONS")
        .WithHeaders("Origin", "X-Requested-With", "Content-Type", "Accept", "Authorization");
    });
});

//Comprimir respuestas
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes;
});

builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Optimal;
});

builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Optimal;
});

//Rate limiter
builder.Services.AddRateLimiter(options =>
{
    //global
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
    RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "desconocido",
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 2,
            Window = TimeSpan.FromSeconds(10)
        }
      )
    );

    //concurrencia
    options.AddPolicy("concurrencia", context =>
    {
        return RateLimitPartition.GetConcurrencyLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "desconocido",
            factory: _ => new ConcurrencyLimiterOptions
            {
                PermitLimit = 1
            });
    });

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
    await context.HttpContext.Response.WriteAsync("Límite de peticiones excedido. Intente más tarde.", cancellationToken);
});



var app = builder.Build();

app.UseResponseCompression(); // Registrar el middleware de compresión.

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c => { 
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Base v1");
    });
}
else
{
    app.UseHttpsRedirection();
}

app.UseForwardedHeaders(new ForwardedHeadersOptions{ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto});

app.UseMiddleware<SecurityHeadersMiddleware>();//Cada respuesta HTTP incluirá los encabezados de seguridad especificados.
app.UseMiddleware<IpRestrictionMiddleware>(); //Registrar middleware para validar IPs permitidas.
app.UseMiddleware<RequestLoggingMiddleware>();//Registrar middleware de peticiones http.
app.UseRateLimiter();// Registrar middleware para limitar número de peticiones.
app.UseManejadorExcepciones();// Registrar el middleware de excepciones.

app.UseRouting();
app.UseCors("CorsPolicy");
app.UseAuthorization();
app.MapControllers();
app.Run();
