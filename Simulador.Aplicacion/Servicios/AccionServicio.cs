using Simulador.Dominio.Entidades;
using Simulador.Dominio.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simulador.Aplicacion.Servicios
{
    public class AccionServicio
    {
        private readonly IAccionRepositorio _accionRepositorio;

        public AccionServicio(IAccionRepositorio accionRepositorio)
        {
            _accionRepositorio = accionRepositorio;
        }

        public async Task<IEnumerable<Accion>> ObtenerTodasAsync() =>
            await _accionRepositorio.ObtenerTodasAsync();

        public async Task<Accion> ObtenerPorIdAsync(int id) =>
            await _accionRepositorio.ObtenerPorIdAsync(id);

        public async Task CrearAccionAsync(string nombre, string ticker, decimal precio)
        {
            var nueva = new Accion
            {
                Nombre = nombre,
                Ticker = ticker,
                PrecioActual = precio
            };
            await _accionRepositorio.AgregarAsync(nueva);
            await _accionRepositorio.GuardarCambiosAsync();
        }

        public async Task ActualizarAccionAsync(Accion accion)
        {
            await _accionRepositorio.ActualizarAsync(accion);
            await _accionRepositorio.GuardarCambiosAsync();
        }

        public async Task EliminarAccionAsync(int id)
        {
            var accion = await _accionRepositorio.ObtenerPorIdAsync(id);
            if (accion != null)
            {
                await _accionRepositorio.EliminarAsync(accion);
                await _accionRepositorio.GuardarCambiosAsync();
            }
        }
    }
}
