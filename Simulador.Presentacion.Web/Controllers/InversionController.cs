using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Simulador.Aplicacion.Servicios;
using Simulador.Dominio.Interfaces;
using Simulador.Presentacion.Web.Models;
using System.Threading.Tasks;

namespace SimuladorWeb.Controllers
{
    public class InversionController : Controller
    {
        private readonly InversionServicio _inversionServicio;
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly IAccionRepositorio _accionRepositorio;

        public InversionController(
            InversionServicio inversionServicio,
            IUsuarioRepositorio usuarioRepositorio,
            IAccionRepositorio accionRepositorio)
        {
            _inversionServicio = inversionServicio;
            _usuarioRepositorio = usuarioRepositorio;
            _accionRepositorio = accionRepositorio;
        }

        [HttpGet]
        public async Task<IActionResult> Realizar()
        {
            var vm = new InversionViewModel
            {
                NuevaInversion = new Simulador.Dominio.Entidades.Inversion(),
                Usuarios = new SelectList(await _usuarioRepositorio.ObtenerTodosAsync(), "Id", "Nombre"),
                Acciones = new SelectList(await _accionRepositorio.ObtenerTodasAsync(), "Id", "Nombre"),
                ListaInversiones = await _inversionServicio.ObtenerTodasAsync()
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Realizar(InversionViewModel vm)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new System.Exception("Corrige los errores antes de continuar.");

                await _inversionServicio.AgregarAsync(vm.NuevaInversion);
                vm.Mensaje = "Inversión registrada exitosamente.";
            }
            catch (System.Exception ex)
            {
                vm.Mensaje = ex.Message;
            }

            // Recargar listas desplegables y lista de inversiones
            vm.Usuarios = new SelectList(await _usuarioRepositorio.ObtenerTodosAsync(), "Id", "Nombre");
            vm.Acciones = new SelectList(await _accionRepositorio.ObtenerTodasAsync(), "Id", "Nombre");
            vm.ListaInversiones = await _inversionServicio.ObtenerTodasAsync();

            // Dejar limpia la nueva inversión
            vm.NuevaInversion = new Simulador.Dominio.Entidades.Inversion();

            return View(vm);
        }
    }
}
