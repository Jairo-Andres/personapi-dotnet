using System.Security.Cryptography;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using personapi_dotnet.Data;

namespace personapi_dotnet.Auth;

public static class AuthSetup
{
    public const string LoginRateLimit = "login";
    public const string SessionCookie = "personapi.sesion";
    private const string ByPath = "SegunRuta";

    public static void AddAuth(this WebApplicationBuilder builder)
    {
        var options = builder.Configuration.GetSection(AuthOptions.Section).Get<AuthOptions>() ?? new AuthOptions();

        // En desarrollo se inventa una clave en cada arranque: así nadie acaba usando una publicada en el repositorio.
        if (options.JwtKey.Length == 0 && builder.Environment.IsDevelopment())
        {
            options.JwtKey = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        }

        if (options.KeyBytes.Length < 32)
        {
            throw new InvalidOperationException("Auth:JwtKey debe tener al menos 32 bytes (ver README).");
        }

        builder.Services.AddSingleton(options);
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<TokenService>();

        builder.Services
            .AddIdentityCore<IdentityUser>(identity =>
            {
                identity.Password.RequiredLength = 10;
                identity.Lockout.MaxFailedAccessAttempts = 5;
                identity.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<PersonaDbContext>()
            .AddSignInManager();

        // Las páginas usan la cookie. La API acepta un token o, para la interfaz Angular, la misma cookie;
        // en ese caso ApiAntiforgery exige además el token CSRF en todo lo que escribe.
        var authentication = builder.Services.AddAuthentication(ByPath)
            .AddPolicyScheme(ByPath, null, policy => policy.ForwardDefaultSelector = context =>
                context.Request.Path.StartsWithSegments("/api") && !UsesCookie(context.Request)
                    ? JwtBearerDefaults.AuthenticationScheme
                    : IdentityConstants.ApplicationScheme)
            .AddJwtBearer(jwt =>
            {
                jwt.MapInboundClaims = false;
                jwt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = AuthOptions.Issuer,
                    ValidAudience = AuthOptions.Issuer,
                    IssuerSigningKey = new SymmetricSecurityKey(options.KeyBytes),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    NameClaimType = JwtRegisteredClaimNames.Name,
                    RoleClaimType = "role",
                    ClockSkew = TimeSpan.FromSeconds(30),
                };
            });
        authentication.AddIdentityCookies();

        builder.Services.AddAntiforgery(antiforgery => antiforgery.HeaderName = ApiAntiforgery.HeaderName);
        builder.Services.ConfigureApplicationCookie(cookie =>
        {
            cookie.Cookie.Name = SessionCookie;
            cookie.LoginPath = "/Cuenta/Login";
            cookie.AccessDeniedPath = "/Cuenta/Denegado";
            cookie.ExpireTimeSpan = TimeSpan.FromHours(8);
        });

        // Todo exige sesión salvo lo marcado con [AllowAnonymous]: olvidarse de proteger algo lo deja cerrado.
        builder.Services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        builder.Services.AddRateLimiter(limiter =>
        {
            limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            limiter.AddPolicy(LoginRateLimit, context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = options.LoginsPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                }));
        });
    }

    /// <summary>Si llega un token manda el token, aunque el navegador envíe también la cookie.</summary>
    private static bool UsesCookie(HttpRequest request) =>
        !request.Headers.ContainsKey(HeaderNames.Authorization) && request.Cookies.ContainsKey(SessionCookie);

    /// <summary>Crea los roles y los usuarios configurados que falten. No cambia los que ya existen.</summary>
    public static async Task InitializeUsersAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var seed in app.Services.GetRequiredService<AuthOptions>().Users)
        {
            if (seed.Role is not (Roles.Lector or Roles.Editor))
            {
                throw new InvalidOperationException($"Auth:Users: el rol «{seed.Role}» no existe.");
            }

            if (await users.FindByNameAsync(seed.Name) is not null)
            {
                continue;
            }

            if (!await roles.RoleExistsAsync(seed.Role))
            {
                EnsureSucceeded(await roles.CreateAsync(new IdentityRole(seed.Role)));
            }

            var user = new IdentityUser(seed.Name) { LockoutEnabled = true };
            EnsureSucceeded(await users.CreateAsync(user, seed.Password));
            EnsureSucceeded(await users.AddToRoleAsync(user, seed.Role));
        }
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                "No se pudo crear un usuario de Auth:Users: " + string.Join(" ", result.Errors.Select(e => e.Description)));
        }
    }
}
