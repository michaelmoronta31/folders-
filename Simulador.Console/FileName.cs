using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Simulador.Dominio.Entidades;
using Simulador.Infraestructura.Datos.Contexto;

class Program
{
    static async Task Main()
    {
        var options = new DbContextOptionsBuilder<SimuladorDbContext>()
            .UseSqlServer("Server=localhost\\SQLEXPRESS;Database=SimuladorDb;Trusted_Connection=True;")
            .Options;

        using var context = new SimuladorDbContext(options);

        // Crear usuario si no existe
        var usuario = await context.Usuarios.FirstOrDefaultAsync(u => u.Nombre == "TestUser");
        if (usuario == null)
        {
            usuario = new Usuario { Nombre = "TestUser", Correo = "test@correo.com", Balance = 1000 };
            context.Usuarios.Add(usuario);
            await context.SaveChangesAsync();
        }

        // Crear acción si no existe
        var accion = await context.Acciones.FirstOrDefaultAsync(a => a.Nombre == "TestAccion");
        if (accion == null)
        {
            accion = new Accion { Nombre = "TestAccion", Ticker = "TST", PrecioActual = 50 };
            context.Acciones.Add(accion);
            await context.SaveChangesAsync();
        }

        // Crear inversión
        var inversion = new Inversion
        {
            UsuarioId = usuario.Id,
            AccionId = accion.Id,
            Cantidad = 5,
            Fecha = DateTime.Now
        };

        context.Inversiones.Add(inversion);
        await context.SaveChangesAsync();

        // Mostrar todas las inversiones con usuario y acción
        var inversiones = await context.Inversiones
            .Include(i => i.Usuario)
            .Include(i => i.Accion)
            .ToListAsync();

        foreach (var inv in inversiones)
        {
            Console.WriteLine($"ID: {inv.Id}, Usuario: {inv.Usuario.Nombre}, Acción: {inv.Accion.Nombre}, Cantidad: {inv.Cantidad}, Fecha: {inv.Fecha}");
        }

        Console.WriteLine("Prueba completada. Presiona cualquier tecla para salir.");
        Console.ReadKey();
    }
}
