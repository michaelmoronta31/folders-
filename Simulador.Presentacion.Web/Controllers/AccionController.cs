using Microsoft.AspNetCore.Mvc;
using Simulador.Aplicacion.Servicios;
using Simulador.Dominio.Entidades;
using System.Threading.Tasks;

namespace SimuladorWeb.Controllers
{
    public class AccionController : Controller
    {
        private readonly AccionServicio _accionServicio;

        public AccionController(AccionServicio accionServicio)
        {
            _accionServicio = accionServicio;
        }

        // LISTAR
        public async Task<IActionResult> Index()
        {
            var acciones = await _accionServicio.ObtenerTodasAsync();
            return View(acciones);
        }

        // CREAR GET
        public IActionResult Crear()
        {
            return View();
        }

        // CREAR POST
        [HttpPost]
        public async Task<IActionResult> Crear(Accion accion)
        {
            if (ModelState.IsValid)
            {
                await _accionServicio.CrearAccionAsync(accion.Nombre, accion.Ticker, accion.PrecioActual);
                return RedirectToAction(nameof(Index));
            }
            return View(accion);
        }

        // EDITAR GET
        public async Task<IActionResult> Editar(int id)
        {
            var accion = await _accionServicio.ObtenerPorIdAsync(id);
            if (accion == null) return NotFound();
            return View(accion);
        }

        // EDITAR POST
        [HttpPost]
        public async Task<IActionResult> Editar(Accion accion)
        {
            if (ModelState.IsValid)
            {
                await _accionServicio.ActualizarAccionAsync(accion);
                return RedirectToAction(nameof(Index));
            }
            return View(accion);
        }

        // ELIMINAR GET
        public async Task<IActionResult> Eliminar(int id)
        {
            var accion = await _accionServicio.ObtenerPorIdAsync(id);
            if (accion == null) return NotFound();
            return View(accion);
        }

        // ELIMINAR POST
        [HttpPost, ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            await _accionServicio.EliminarAccionAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
