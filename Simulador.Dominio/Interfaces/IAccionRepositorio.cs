using Simulador.Dominio.Entidades;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simulador.Dominio.Interfaces
{
    public interface IAccionRepositorio
    {
        Task<Accion> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Accion>> ObtenerTodasAsync();
        Task AgregarAsync(Accion accion);
        Task ActualizarAsync(Accion accion);
        Task EliminarAsync(Accion accion);
        Task GuardarCambiosAsync();
    }
}
