using Simulador.Dominio.Entidades;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simulador.Dominio.Interfaces
{
    public interface IInversionRepositorio
    {
        Task<Inversion> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Inversion>> ObtenerPorUsuarioAsync(int usuarioId);
        Task<IEnumerable<Inversion>> ObtenerTodasConRelacionAsync();

        Task<IEnumerable<Inversion>> ObtenerTodasAsync();
        Task AgregarAsync(Inversion inversion);
        Task ActualizarAsync(Inversion inversion);
        Task EliminarAsync(int id);
        Task GuardarCambiosAsync();
        
    }
}
