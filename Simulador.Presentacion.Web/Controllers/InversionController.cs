using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulador.Dominio.Entidades;
using Simulador.Infraestructura.Datos.Contexto;
using System.Threading.Tasks;
using System.Linq;

public class InversionController : Controller
{
    private readonly SimuladorDbContext _context;

    public InversionController(SimuladorDbContext context)
    {
        _context = context;
    }

    // GET: Formulario + lista inicial
    [HttpGet]
    public async Task<IActionResult> Realizar()
    {
        ViewBag.Usuarios = await _context.Usuarios.ToListAsync();
        ViewBag.Acciones = await _context.Acciones.ToListAsync();

        // ⚡ Incluimos Usuario y Accion para que PrecioActual esté disponible
        var inversiones = await _context.Inversiones
            .Include(i => i.Usuario)
            .Include(i => i.Accion)
            .ToListAsync();

        ViewBag.Inversiones = inversiones;
        return View();
    }

    // POST: Guardar inversión vía AJAX
    [HttpPost]
    public async Task<IActionResult> GuardarInversion([FromBody] InversionDTO model)
    {
        if (model.UsuarioId < 1 || model.AccionId < 1 || model.Cantidad < 1)
            return BadRequest("Por favor complete todos los campos correctamente.");

        try
        {
            var inv = new Inversion
            {
                UsuarioId = model.UsuarioId,
                AccionId = model.AccionId,
                Cantidad = model.Cantidad,
                Fecha = System.DateTime.Now
            };

            _context.Inversiones.Add(inv);
            await _context.SaveChangesAsync();

            var inversiones = await _context.Inversiones
                .Include(i => i.Usuario)
                .Include(i => i.Accion)
                .Select(i => new {
                    usuario = i.Usuario.Nombre,
                    accion = i.Accion.Nombre,
                    cantidad = i.Cantidad,
                    precio = i.Accion.PrecioActual,
                    total = i.Cantidad * i.Accion.PrecioActual,
                    fecha = i.Fecha.ToString("dd/MM/yyyy HH:mm")
                })
                .ToListAsync();

            return Json(inversiones);
        }
        catch (System.Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
