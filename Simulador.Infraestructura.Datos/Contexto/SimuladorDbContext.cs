using Microsoft.EntityFrameworkCore;
using Simulador.Dominio.Entidades;
using System;

namespace Simulador.Infraestructura.Datos.Contexto
{
    public class SimuladorDbContext : DbContext
    {
        public SimuladorDbContext(DbContextOptions<SimuladorDbContext> options)
            : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Accion> Acciones { get; set; }
        public DbSet<Inversion> Inversiones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

        }
    }
}
