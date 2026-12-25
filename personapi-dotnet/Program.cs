using System.Reflection;
using Microsoft.OpenApi;
using personapi_dotnet.Data;
using personapi_dotnet.Infrastructure;
using personapi_dotnet.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddDatabase();
builder.Services.AddScoped<PersonaService>();
builder.Services.AddScoped<ProfesionService>();
builder.Services.AddScoped<EstudioService>();
builder.Services.AddScoped<TelefonoService>();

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
        Version = "v1",
        Description = "Gestión de personas, profesiones, estudios y teléfonos.",
    });
    options.IncludeXmlComments(Assembly.GetExecutingAssembly());
});

var app = builder.Build();

await app.InitializeDatabaseAsync();

app.UseExceptionHandler("/Home/Error");

// La API ya responde sus errores en JSON; solo las páginas web necesitan una vista para el 404.
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api"),
    web => web.UseStatusCodePagesWithReExecute("/Home/Error", "?codigo={0}"));

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseRouting();

app.MapHealthChecks("/health");
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

app.Run();
