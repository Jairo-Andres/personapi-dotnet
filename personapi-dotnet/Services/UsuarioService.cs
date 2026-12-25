using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;
using personapi_dotnet.Data;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Services;

/// <summary>
/// Cuentas de usuario. Nadie puede cambiar su propio rol ni eliminarse: así siempre queda alguien que administre.
/// </summary>
public class UsuarioService(
    PersonaDbContext db, UserManager<IdentityUser> users, AuthOptions options, TimeProvider time)
{
    public async Task<PagedResult<UsuarioDto>> ListAsync(ListQuery query, CancellationToken ct)
    {
        IQueryable<IdentityUser> rows = db.Users;
        if (query.LikePattern() is { } like)
        {
            rows = rows.Where(u => EF.Functions.Like(u.UserName!, like, Paging.Escape));
        }

        var page = await rows.OrderBy(u => u.NormalizedUserName).ToPageAsync(query, u => u, ct);
        var ids = page.Items.Select(u => u.Id).ToList();
        var roles = await db.UserRoles
            .Where(ur => ids.Contains(ur.UserId))
            .Join(db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, r.Name })
            .ToListAsync(ct);
        return new PagedResult<UsuarioDto>(
            [.. page.Items.Select(u => ToDto(u, [.. roles.Where(r => r.UserId == u.Id).Select(r => r.Name!)]))],
            page.Total, page.Pagina, page.Tamano);
    }

    public async Task<UsuarioDto?> GetAsync(string nombre) =>
        await users.FindByNameAsync(nombre) is { } user ? ToDto(user, await users.GetRolesAsync(user)) : null;

    public async Task<OperationResult> CreateAsync(UsuarioNuevoDto dto)
    {
        var user = new IdentityUser(dto.Nombre);
        var created = await users.CreateAsync(user, dto.Clave);
        return created.Succeeded
            ? ToResult(await users.AddToRolesAsync(user, Roles.Incluidos(dto.Rol)), "")
            : ToResult(created, nameof(dto.Clave));
    }

    /// <param name="nombre">Cuenta que se cambia.</param>
    /// <param name="dto">Datos nuevos.</param>
    /// <param name="actor">Quién lo pide.</param>
    public async Task<OperationResult> UpdateAsync(string nombre, UsuarioEdicionDto dto, string actor)
    {
        if (await users.FindByNameAsync(nombre) is not { } user)
        {
            return OperationResult.NotFound;
        }

        if (IsSame(user, actor))
        {
            return OperationResult.Conflict("", "No puedes cambiar tu propio rol. Tu contraseña se cambia en «Mi cuenta».");
        }

        if (options.FindSeed(user.UserName!)?.Shared == true)
        {
            return SharedAccount;
        }

        if (!string.IsNullOrEmpty(dto.Clave))
        {
            var reset = await users.ResetPasswordAsync(user, await users.GeneratePasswordResetTokenAsync(user), dto.Clave);
            if (!reset.Succeeded)
            {
                return ToResult(reset, nameof(dto.Clave));
            }
        }

        var roles = await users.GetRolesAsync(user);
        if (roles.ToHashSet().SetEquals(Roles.Incluidos(dto.Rol)))
        {
            return OperationResult.Ok;
        }

        await users.RemoveFromRolesAsync(user, roles);
        await users.AddToRolesAsync(user, Roles.Incluidos(dto.Rol));
        db.Cambios.Add(new Cambio
        {
            Fecha = time.GetUtcNow().UtcDateTime,
            Usuario = actor,
            Accion = Cambio.Edicion,
            Entidad = Cambio.Usuarios,
            Clave = user.UserName!,
            Campos = "Rol",
        });
        // Cierra sus sesiones y anula sus tokens: el rol anterior no puede seguir valiendo.
        return ToResult(await users.UpdateSecurityStampAsync(user), "");
    }

    /// <param name="nombre">Cuenta que se elimina.</param>
    /// <param name="actor">Quién lo pide.</param>
    public async Task<OperationResult> DeleteAsync(string nombre, string actor)
    {
        if (await users.FindByNameAsync(nombre) is not { } user)
        {
            return OperationResult.NotFound;
        }

        if (IsSame(user, actor))
        {
            return OperationResult.Conflict("", "No puedes eliminar tu propia cuenta.");
        }

        return options.FindSeed(user.UserName!) is null
            ? ToResult(await users.DeleteAsync(user), "")
            : OperationResult.Conflict("", "Esta cuenta viene de la configuración del servidor y volvería a crearse.");
    }

    public async Task<OperationResult> ChangeOwnPasswordAsync(IdentityUser user, CambioClaveDto dto)
    {
        if (options.FindSeed(user.UserName!)?.Shared == true)
        {
            return SharedAccount;
        }

        return ToResult(await users.ChangePasswordAsync(user, dto.Actual, dto.Nueva), nameof(dto.Nueva));
    }

    private static OperationResult SharedAccount =>
        OperationResult.Conflict("", "Es una cuenta compartida de demostración y no se puede cambiar.");

    private static bool IsSame(IdentityUser user, string name) =>
        string.Equals(user.UserName, name, StringComparison.OrdinalIgnoreCase);

    private UsuarioDto ToDto(IdentityUser user, ICollection<string> roles)
    {
        var seed = options.FindSeed(user.UserName!);
        return new UsuarioDto(user.UserName!, Roles.Principal(roles), seed?.Shared == true, seed is not null);
    }

    private static OperationResult ToResult(IdentityResult result, string passwordField)
    {
        if (result.Succeeded)
        {
            return OperationResult.Ok;
        }

        var error = result.Errors.First();
        return error.Code switch
        {
            nameof(IdentityErrorDescriber.ConcurrencyFailure) => OperationResult.Stale,
            nameof(IdentityErrorDescriber.DuplicateUserName) =>
                OperationResult.Conflict(nameof(UsuarioNuevoDto.Nombre), error.Description),
            nameof(IdentityErrorDescriber.InvalidUserName) =>
                OperationResult.InvalidField(nameof(UsuarioNuevoDto.Nombre), error.Description),
            nameof(IdentityErrorDescriber.PasswordMismatch) =>
                OperationResult.InvalidField(nameof(CambioClaveDto.Actual), error.Description),
            _ => OperationResult.InvalidField(passwordField, string.Join(" ", result.Errors.Select(e => e.Description))),
        };
    }
}
