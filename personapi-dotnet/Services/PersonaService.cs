using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Contracts;
using personapi_dotnet.Data;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Services;

public class PersonaService(PersonaDbContext db)
{
    public Task<PagedResult<PersonaDto>> ListAsync(ListQuery query, CancellationToken ct)
    {
        IQueryable<Persona> rows = db.Personas;
        if (query.LikePattern() is { } like)
        {
            rows = rows.Where(p => EF.Functions.Like(p.Cc.ToString(), like, Paging.Escape)
                || EF.Functions.Like(p.Nombre + " " + p.Apellido, like, Paging.Escape));
        }

        return rows.OrderBy(p => p.Cc).ToPageAsync(query, PersonaDto.From, ct);
    }

    public async Task<PersonaDto?> GetAsync(long cc, CancellationToken ct) =>
        await db.Personas.FindAsync([cc], ct) is { } persona ? PersonaDto.From(persona) : null;

    /// <summary>La persona con sus teléfonos y estudios.</summary>
    public async Task<PersonaFicha?> GetFichaAsync(long cc, CancellationToken ct)
    {
        var persona = await db.Personas.AsNoTracking()
            .Include(p => p.Telefonos)
            .Include(p => p.Estudios).ThenInclude(e => e.IdProfNavigation)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Cc == cc, ct);
        return persona is null
            ? null
            : new PersonaFicha(
                PersonaDto.From(persona),
                [.. persona.Telefonos.OrderBy(t => t.Num).Select(TelefonoDto.From)],
                [.. persona.Estudios.OrderBy(e => e.Fecha).Select(EstudioDto.From)]);
    }

    public async Task<OperationResult> CreateAsync(PersonaDto dto, CancellationToken ct)
    {
        if (await db.Personas.AnyAsync(p => p.Cc == dto.Cc, ct))
        {
            return OperationResult.Conflict(nameof(dto.Cc), "Ya hay una persona registrada con esa cédula.");
        }

        var persona = new Persona { Cc = dto.Cc };
        dto.CopyTo(persona);
        db.Personas.Add(persona);
        await db.SaveChangesAsync(ct);
        dto.Version = persona.Version;
        return OperationResult.Ok;
    }

    public async Task<OperationResult> UpdateAsync(PersonaDto dto, CancellationToken ct)
    {
        if (await db.Personas.FindAsync([dto.Cc], ct) is not { } persona)
        {
            return OperationResult.NotFound;
        }

        return await db.UpdateAsync(persona, dto.Version, () => dto.CopyTo(persona), ct);
    }

    /// <summary>No borra en cascada: perder teléfonos y estudios sin avisar sería peor que pedir un paso más.</summary>
    public async Task<OperationResult> DeleteAsync(long cc, CancellationToken ct)
    {
        if (await db.Personas.FindAsync([cc], ct) is not { } persona)
        {
            return OperationResult.NotFound;
        }

        if (await db.Telefonos.AnyAsync(t => t.Duenio == cc, ct) || await db.Estudios.AnyAsync(e => e.CcPer == cc, ct))
        {
            return OperationResult.Conflict("", "La persona tiene teléfonos o estudios registrados. Elimínalos primero.");
        }

        db.Personas.Remove(persona);
        await db.SaveChangesAsync(ct);
        return OperationResult.Ok;
    }
}
