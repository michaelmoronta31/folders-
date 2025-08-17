using Microsoft.EntityFrameworkCore;
using Simulador.Dominio.Entidades;
using Simulador.Dominio.Interfaces;
using Simulador.Infraestructura.Datos.Contexto;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Simulador.Infraestructura.Datos.Repositorios
{
    public class InversionRepositorio : IInversionRepositorio
    {
        private readonly SimuladorDbContext _context;

        public InversionRepositorio(SimuladorDbContext context)
        {
            _context = context;
        }

        public async Task<Inversion> ObtenerPorIdAsync(int id)
        {
            return await _context.Inversiones
                .Include(i => i.Usuario)
                .Include(i => i.Accion)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<IEnumerable<Inversion>> ObtenerPorUsuarioAsync(int usuarioId)
        {
            return await _context.Inversiones
                .Include(i => i.Usuario)
                .Include(i => i.Accion)
                .Where(i => i.UsuarioId == usuarioId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Inversion>> ObtenerTodasAsync()
        {
            return await _context.Inversiones.ToListAsync();
        }

        public async Task<IEnumerable<Inversion>> ObtenerTodasConRelacionAsync()
        {
            return await _context.Inversiones
                .Include(i => i.Usuario)
                .Include(i => i.Accion)
                .ToListAsync();
        }

        public async Task AgregarAsync(Inversion inversion)
        {
            await _context.Inversiones.AddAsync(inversion);
        }

        public async Task ActualizarAsync(Inversion inversion)
        {
            _context.Inversiones.Update(inversion);
        }

        public async Task EliminarAsync(int id)
        {
            var inversion = await _context.Inversiones.FindAsync(id);
            if (inversion != null)
            {
                _context.Inversiones.Remove(inversion);
            }
        }

        public async Task GuardarCambiosAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
