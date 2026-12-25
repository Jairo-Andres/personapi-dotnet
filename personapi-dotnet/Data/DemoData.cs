using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Data;

/// <summary>Los mismos datos inventados del laboratorio (<c>docs/laboratorio/persona_dml_ms.sql</c>).</summary>
public static class DemoData
{
    public static async Task SeedAsync(PersonaDbContext db)
    {
        if (await db.Personas.AnyAsync() || await db.Profesions.AnyAsync())
        {
            return;
        }

        db.Personas.AddRange(
            new Persona { Cc = 123456, Nombre = "Juan", Apellido = "Pérez", Genero = "M", Edad = 22 },
            new Persona { Cc = 234567, Nombre = "Julián", Apellido = "López", Genero = "M", Edad = 23 },
            new Persona { Cc = 345678, Nombre = "Juliana", Apellido = "Pinto", Genero = "F", Edad = 21 });

        db.Profesions.AddRange(
            new Profesion { Id = 1, Nom = "Ingeniería de Sistemas", Des = "Desarrolla soluciones de software" },
            new Profesion { Id = 2, Nom = "Periodismo", Des = "Informa sobre hechos de la actualidad" },
            new Profesion { Id = 3, Nom = "Medicina", Des = "Trata enfermedades" });

        db.Estudios.AddRange(
            new Estudio { IdProf = 1, CcPer = 123456, Fecha = new(2019, 1, 1), Univer = "Universidad Nacional" },
            new Estudio { IdProf = 2, CcPer = 234567, Fecha = new(2020, 1, 1), Univer = "Universidad Javeriana" },
            new Estudio { IdProf = 3, CcPer = 345678, Fecha = new(2021, 1, 1), Univer = "Universidad de los Andes" });

        db.Telefonos.AddRange(
            new Telefono { Num = "3223654789", Oper = "Claro", Duenio = 123456 },
            new Telefono { Num = "3145792456", Oper = "Movistar", Duenio = 234567 },
            new Telefono { Num = "3159287754", Oper = "Tigo", Duenio = 345678 });

        await db.SaveChangesAsync();
    }
}
