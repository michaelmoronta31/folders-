using Microsoft.AspNetCore.Mvc;
using Simulador.Dominio.Entidades;
using Simulador.Dominio.Interfaces;
using System.Threading.Tasks;

namespace SimuladorWeb.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public UsuarioController(IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _usuarioRepositorio.ObtenerTodosAsync();
            return View(usuarios);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Usuario usuario)
        {
            if (await _usuarioRepositorio.ExisteCorreoAsync(usuario.Correo))
            {
                ModelState.AddModelError("Correo", "Este correo ya está registrado.");
            }

            if (ModelState.IsValid)
            {
                await _usuarioRepositorio.AgregarAsync(usuario);
                await _usuarioRepositorio.GuardarCambiosAsync();
                return RedirectToAction("Index");
            }

            return View(usuario);
        }

        // Acción GET para mostrar formulario de edición
        public async Task<IActionResult> Editar(int id)
        {
            var usuario = await _usuarioRepositorio.ObtenerPorIdAsync(id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        // Acción POST para guardar cambios después de editar
        [HttpPost]
        public async Task<IActionResult> Editar(Usuario usuario)
        {
            if (await _usuarioRepositorio.ExisteCorreoAsync(usuario.Correo))
            {
                // Aquí podrías validar que el correo no pertenezca a otro usuario diferente
                ModelState.AddModelError("Correo", "Este correo ya está registrado.");
            }

            if (ModelState.IsValid)
            {
                await _usuarioRepositorio.ActualizarAsync(usuario);
                await _usuarioRepositorio.GuardarCambiosAsync();
                return RedirectToAction("Index");
            }
            return View(usuario);
        }

        // Acción GET para confirmar eliminación
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuario = await _usuarioRepositorio.ObtenerPorIdAsync(id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        // Acción POST para eliminar usuario
        [HttpPost, ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var usuario = await _usuarioRepositorio.ObtenerPorIdAsync(id);
            if (usuario == null) return NotFound();

            // Aquí debes implementar método para eliminar en el repositorio
            await _usuarioRepositorio.EliminarAsync(usuario);
            await _usuarioRepositorio.GuardarCambiosAsync();

            return RedirectToAction("Index");
        }
    }
}

