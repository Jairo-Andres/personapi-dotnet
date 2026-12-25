using System.Security.Claims;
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
            .AddErrorDescriber<ErroresDeIdentity>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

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
                jwt.Events = new JwtBearerEvents { OnTokenValidated = RejectOldTokenAsync };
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

        // Cada cuánto se comprueba que una sesión abierta sigue valiendo: si se borra la cuenta, cambia de rol
        // o de contraseña, las demás sesiones se cierran en ese plazo.
        builder.Services.Configure<SecurityStampValidatorOptions>(stamp => stamp.ValidationInterval = TimeSpan.FromMinutes(1));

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

    private static async Task RejectOldTokenAsync(TokenValidatedContext context)
    {
        var users = context.HttpContext.RequestServices.GetRequiredService<UserManager<IdentityUser>>();
        var id = context.Principal!.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (id is null || await users.FindByIdAsync(id) is not { } user || !TokenService.IsCurrent(context.Principal!, user))
        {
            context.Fail("La cuenta cambió después de emitir el token.");
        }
    }

    /// <summary>
    /// Crea los roles y los usuarios configurados que falten. A los que ya existen no les cambia ni la
    /// contraseña ni el rol.
    /// </summary>
    public static async Task InitializeUsersAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var role in Roles.Todos)
        {
            if (!await roles.RoleExistsAsync(role))
            {
                EnsureSucceeded(await roles.CreateAsync(new IdentityRole(role)));
            }
        }

        foreach (var seed in app.Services.GetRequiredService<AuthOptions>().Users)
        {
            if (!Roles.Todos.Contains(seed.Role))
            {
                throw new InvalidOperationException($"Auth:Users: el rol «{seed.Role}» no existe.");
            }

            var user = await users.FindByNameAsync(seed.Name);
            if (user is null)
            {
                user = new IdentityUser(seed.Name);
                EnsureSucceeded(await users.CreateAsync(user, seed.Password));
                EnsureSucceeded(await users.AddToRolesAsync(user, Roles.Incluidos(seed.Role)));
            }

            if (user.LockoutEnabled == seed.Shared)
            {
                EnsureSucceeded(await users.SetLockoutEnabledAsync(user, !seed.Shared));
            }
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
