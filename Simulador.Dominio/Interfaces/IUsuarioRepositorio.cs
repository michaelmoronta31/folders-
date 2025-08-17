using Simulador.Dominio.Entidades;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simulador.Dominio.Interfaces
{
    public interface IUsuarioRepositorio
    {
        Task<Usuario> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Usuario>> ObtenerTodosAsync();
        Task AgregarAsync(Usuario usuario);
        Task ActualizarAsync(Usuario usuario);
        Task<bool> ExisteCorreoAsync(string correo);
        Task EliminarAsync(Usuario usuario);
        Task GuardarCambiosAsync();
    }
}

