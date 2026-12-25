using System.Reflection;
using Microsoft.OpenApi;
using personapi_dotnet.Auth;
using personapi_dotnet.Data;
using personapi_dotnet.Infrastructure;
using personapi_dotnet.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddTelemetry();
builder.AddDatabase();
builder.AddAuth();
builder.Services.AddScoped<PersonaService>();
builder.Services.AddScoped<ProfesionService>();
builder.Services.AddScoped<EstudioService>();
builder.Services.AddScoped<TelefonoService>();
builder.Services.AddScoped<CambioService>();
builder.Services.AddScoped<ResumenService>();
builder.Services.AddScoped<UsuarioService>();

builder.Services.AddStaticFileCompression();
builder.Services.AddControllersWithViews();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("base-de-datos");

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "personapi-dotnet",
        Version = "2.0",
        Description = "Gestión de personas, profesiones, estudios y teléfonos.",
    });
    options.IncludeXmlComments(Assembly.GetExecutingAssembly());
    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Pega el token que devuelve /api/Auth/login.",
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("bearer", document)] = [],
    });
});

var app = builder.Build();

await app.InitializeDatabaseAsync();
await app.InitializeUsersAsync();

app.UseSecurityHeaders();
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseExceptionHandler("/Home/Error");

// Un código de error sin cuerpo se completa con JSON en la API y con una página en la web.
app.UseWhen(
    context => context.Request.Path.StartsWithSegments("/api"),
    api => api.UseStatusCodePages());
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api"),
    web => web.UseStatusCodePagesWithReExecute("/Home/Error", "?codigo={0}"));

if (app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFileCompression();
app.UseStaticFiles(ClienteWeb.StaticFiles);
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseApiAntiforgery();
app.UseAuthorization();

app.MapHealthChecks("/health").AllowAnonymous();
app.MapClienteWeb();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

app.Run();
