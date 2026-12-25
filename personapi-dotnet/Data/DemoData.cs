using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Data;

/// <summary>
/// Datos inventados. Los tres primeros registros de cada tabla son los del laboratorio
/// (<c>docs/laboratorio/persona_dml_ms.sql</c>). El resto usa cédulas y prefijos telefónicos sin asignar,
/// para no coincidir con los de nadie.
/// </summary>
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
            new Persona { Cc = 345678, Nombre = "Juliana", Apellido = "Pinto", Genero = "F", Edad = 21 },
            new Persona { Cc = 9000123001, Nombre = "Valentina", Apellido = "Torres", Genero = "F", Edad = 19 },
            new Persona { Cc = 9000123002, Nombre = "Santiago", Apellido = "Gómez", Genero = "M", Edad = 20 },
            new Persona { Cc = 9000123003, Nombre = "Mariana", Apellido = "Ríos", Genero = "F", Edad = 24 },
            new Persona { Cc = 9000123004, Nombre = "Mateo", Apellido = "Castaño", Genero = "M", Edad = 26 },
            new Persona { Cc = 9000123005, Nombre = "Camila", Apellido = "Herrera", Genero = "F", Edad = 27 },
            new Persona { Cc = 9000123006, Nombre = "Nicolás", Apellido = "Vargas", Genero = "M", Edad = 28 },
            new Persona { Cc = 9000123007, Nombre = "Isabela", Apellido = "Cárdenas", Genero = "F", Edad = 29 },
            new Persona { Cc = 9000123008, Nombre = "Andrés", Apellido = "Moreno", Genero = "M", Edad = 31 },
            new Persona { Cc = 9000123009, Nombre = "Paula", Apellido = "Quintero", Genero = "F", Edad = 33 },
            new Persona { Cc = 9000123010, Nombre = "Felipe", Apellido = "Rincón", Genero = "M", Edad = 34 },
            new Persona { Cc = 9000123011, Nombre = "Daniela", Apellido = "Ospina", Genero = "F", Edad = 36 },
            new Persona { Cc = 9000123012, Nombre = "Sebastián", Apellido = "Mejía", Genero = "M", Edad = 38 },
            new Persona { Cc = 9000123013, Nombre = "Laura", Apellido = "Salazar", Genero = "F", Edad = 39 },
            new Persona { Cc = 9000123014, Nombre = "Diego", Apellido = "Navarro", Genero = "M", Edad = 41 },
            new Persona { Cc = 9000123015, Nombre = "Carolina", Apellido = "Duarte", Genero = "F", Edad = 43 },
            new Persona { Cc = 9000123016, Nombre = "Tomás", Apellido = "Beltrán", Genero = "M", Edad = 47 },
            new Persona { Cc = 9000123017, Nombre = "Gloria", Apellido = "Arango", Genero = "F", Edad = 52 },
            new Persona { Cc = 9000123018, Nombre = "Hernán", Apellido = "Pardo", Genero = "M", Edad = 55 },
            new Persona { Cc = 9000123019, Nombre = "Beatriz", Apellido = "Lozano", Genero = "F", Edad = 58 },
            new Persona { Cc = 9000123020, Nombre = "Álvaro", Apellido = "Cifuentes", Genero = "M", Edad = 63 },
            new Persona { Cc = 9000123021, Nombre = "Rosa", Apellido = "Montoya", Genero = "F", Edad = 71 });

        db.Profesions.AddRange(
            new Profesion { Id = 1, Nom = "Ingeniería de Sistemas", Des = "Desarrolla soluciones de software" },
            new Profesion { Id = 2, Nom = "Periodismo", Des = "Informa sobre hechos de la actualidad" },
            new Profesion { Id = 3, Nom = "Medicina", Des = "Trata enfermedades" },
            new Profesion { Id = 4, Nom = "Arquitectura", Des = "Diseña edificios y espacios" },
            new Profesion { Id = 5, Nom = "Derecho", Des = "Asesora y representa ante la ley" },
            new Profesion { Id = 6, Nom = "Psicología", Des = "Estudia el comportamiento" },
            new Profesion { Id = 7, Nom = "Contaduría Pública", Des = "Lleva y revisa las cuentas" },
            new Profesion { Id = 8, Nom = "Diseño Gráfico", Des = "Comunica con imágenes" });

        db.Estudios.AddRange(
            new Estudio { IdProf = 1, CcPer = 123456, Fecha = new(2019, 1, 1), Univer = "Universidad Nacional" },
            new Estudio { IdProf = 2, CcPer = 234567, Fecha = new(2020, 1, 1), Univer = "Universidad Javeriana" },
            new Estudio { IdProf = 3, CcPer = 345678, Fecha = new(2021, 1, 1), Univer = "Universidad de los Andes" },
            new Estudio { IdProf = 1, CcPer = 9000123001, Fecha = new(2025, 6, 30), Univer = "Universidad Nacional" },
            new Estudio { IdProf = 1, CcPer = 9000123002, Fecha = new(2025, 12, 15), Univer = "Universidad Javeriana" },
            new Estudio { IdProf = 6, CcPer = 9000123003, Fecha = new(2023, 6, 30), Univer = "Universidad de los Andes" },
            new Estudio { IdProf = 1, CcPer = 9000123004, Fecha = new(2022, 12, 15), Univer = "Universidad de Antioquia" },
            new Estudio { IdProf = 3, CcPer = 9000123005, Fecha = new(2023, 6, 30), Univer = "Universidad del Valle" },
            new Estudio { IdProf = 8, CcPer = 9000123006, Fecha = new(2020, 12, 15), Univer = "Universidad del Rosario" },
            new Estudio { IdProf = 5, CcPer = 9000123007, Fecha = new(2021, 6, 30), Univer = "Universidad Nacional" },
            new Estudio { IdProf = 1, CcPer = 9000123008, Fecha = new(2018, 12, 15), Univer = "Universidad Javeriana" },
            new Estudio { IdProf = 7, CcPer = 9000123008, Fecha = new(2022, 6, 30), Univer = "Universidad de los Andes" },
            new Estudio { IdProf = 6, CcPer = 9000123009, Fecha = new(2017, 12, 15), Univer = "Universidad de Antioquia" },
            new Estudio { IdProf = 4, CcPer = 9000123010, Fecha = new(2016, 6, 30), Univer = "Universidad del Valle" },
            new Estudio { IdProf = 3, CcPer = 9000123011, Fecha = new(2016, 12, 15), Univer = "Universidad del Rosario" },
            new Estudio { IdProf = 1, CcPer = 9000123012, Fecha = new(2018, 6, 30), Univer = "Universidad Nacional" },
            new Estudio { IdProf = 5, CcPer = 9000123013, Fecha = new(2019, 12, 15), Univer = "Universidad Javeriana" },
            new Estudio { IdProf = 2, CcPer = 9000123013, Fecha = new(2021, 6, 30), Univer = "Universidad de los Andes" },
            new Estudio { IdProf = 7, CcPer = 9000123014, Fecha = new(2015, 12, 15), Univer = "Universidad de Antioquia" },
            new Estudio { IdProf = 3, CcPer = 9000123015, Fecha = new(2020, 6, 30), Univer = "Universidad del Valle" },
            new Estudio { IdProf = 4, CcPer = 9000123016, Fecha = new(2017, 12, 15), Univer = "Universidad del Rosario" },
            new Estudio { IdProf = 5, CcPer = 9000123017, Fecha = new(2019, 6, 30), Univer = "Universidad Nacional" },
            new Estudio { IdProf = 6, CcPer = 9000123019, Fecha = new(2022, 12, 15), Univer = "Universidad Javeriana" });

        db.Telefonos.AddRange(
            new Telefono { Num = "3223654789", Oper = "Claro", Duenio = 123456 },
            new Telefono { Num = "3145792456", Oper = "Movistar", Duenio = 234567 },
            new Telefono { Num = "3159287754", Oper = "Tigo", Duenio = 345678 },
            new Telefono { Num = "3995550101", Oper = "Claro", Duenio = 9000123001 },
            new Telefono { Num = "3995550102", Oper = "Movistar", Duenio = 9000123002 },
            new Telefono { Num = "3995550103", Oper = "Tigo", Duenio = 9000123003 },
            new Telefono { Num = "3995550104", Oper = "Claro", Duenio = 9000123004 },
            new Telefono { Num = "3995550105", Oper = "WOM", Duenio = 9000123005 },
            new Telefono { Num = "3995550107", Oper = "Tigo", Duenio = 9000123007 },
            new Telefono { Num = "3995550108", Oper = "Claro", Duenio = 9000123008 },
            new Telefono { Num = "3995550109", Oper = "Claro", Duenio = 9000123009 },
            new Telefono { Num = "3995550110", Oper = "Movistar", Duenio = 9000123010 },
            new Telefono { Num = "3995550111", Oper = "Tigo", Duenio = 9000123011 },
            new Telefono { Num = "3995550112", Oper = "Claro", Duenio = 9000123012 },
            new Telefono { Num = "3995550113", Oper = "WOM", Duenio = 9000123013 },
            new Telefono { Num = "3995550114", Oper = "Movistar", Duenio = 9000123014 },
            new Telefono { Num = "3995550115", Oper = "Tigo", Duenio = 9000123015 },
            new Telefono { Num = "3995550116", Oper = "Claro", Duenio = 9000123016 },
            new Telefono { Num = "3995550117", Oper = "Claro", Duenio = 9000123017 },
            new Telefono { Num = "3995550119", Oper = "Tigo", Duenio = 9000123019 },
            new Telefono { Num = "3995550120", Oper = "Claro", Duenio = 9000123020 },
            new Telefono { Num = "3995550131", Oper = "Tigo", Duenio = 9000123008 });

        await db.SaveChangesAsync();
    }
}
