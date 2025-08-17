using Microsoft.EntityFrameworkCore;
using Simulador.Dominio.Entidades;
using Simulador.Dominio.Interfaces;
using Simulador.Infraestructura.Datos.Contexto;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Simulador.Infraestructura.Datos.Repositorios
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly SimuladorDbContext _context;

        public UsuarioRepositorio(SimuladorDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario> ObtenerPorIdAsync(int id) =>
            await _context.Usuarios.FindAsync(id);

        public async Task<IEnumerable<Usuario>> ObtenerTodosAsync() =>
            await _context.Usuarios.ToListAsync();

        public async Task AgregarAsync(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
        }

        public Task ActualizarAsync(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            return Task.CompletedTask;
        }

        public async Task<bool> ExisteCorreoAsync(string correo) =>
            await _context.Usuarios.AnyAsync(u => u.Correo == correo);

        public async Task GuardarCambiosAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task EliminarAsync(Usuario usuario)
        {
            _context.Usuarios.Remove(usuario);
            await Task.CompletedTask;
        }

    }
}
