using Simulador.Dominio.Entidades;
using Simulador.Dominio.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simulador.Aplicacion.Servicios
{
    public class UsuarioServicio
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public UsuarioServicio(IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        public async Task<Usuario> ObtenerPorIdAsync(int id) =>
            await _usuarioRepositorio.ObtenerPorIdAsync(id);

        public async Task<IEnumerable<Usuario>> ObtenerTodosAsync() =>
            await _usuarioRepositorio.ObtenerTodosAsync();

        public async Task RegistrarUsuarioAsync(string nombre, string correo)
        {
            var nuevo = new Usuario
            {
                Nombre = nombre,
                Correo = correo,
                Balance = 10000M
            };
            await _usuarioRepositorio.AgregarAsync(nuevo);
            await _usuarioRepositorio.GuardarCambiosAsync();
        }
    }
}
