using Microsoft.EntityFrameworkCore;
using Simulador.Dominio.Entidades;
using Simulador.Dominio.Interfaces;
using Simulador.Infraestructura.Datos.Contexto;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Simulador.Infraestructura.Datos.Repositorios
{
    public class AccionRepositorio : IAccionRepositorio
    {
        private readonly SimuladorDbContext _context;

        public AccionRepositorio(SimuladorDbContext context)
        {
            _context = context;
        }

        public async Task<Accion> ObtenerPorIdAsync(int id) =>
            await _context.Acciones.FindAsync(id);

        public async Task<IEnumerable<Accion>> ObtenerTodasAsync() =>
            await _context.Acciones.ToListAsync();

        public async Task AgregarAsync(Accion accion)
        {
            await _context.Acciones.AddAsync(accion);
        }

        public Task ActualizarAsync(Accion accion)
        {
            _context.Acciones.Update(accion);
            return Task.CompletedTask;
        }
        public Task EliminarAsync(Accion accion) 
        {
            _context.Acciones.Remove(accion);
            return Task.CompletedTask;
        }
        public async Task GuardarCambiosAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
