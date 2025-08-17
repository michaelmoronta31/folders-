using Simulador.Dominio.Entidades;
using Simulador.Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simulador.Aplicacion.Servicios
{
    public class InversionServicio
    {
        private readonly IInversionRepositorio _inversionRepositorio;
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly IAccionRepositorio _accionRepositorio;

        public InversionServicio(
            IInversionRepositorio inversionRepositorio,
            IUsuarioRepositorio usuarioRepositorio,
            IAccionRepositorio accionRepositorio)
        {
            _inversionRepositorio = inversionRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
            _accionRepositorio = accionRepositorio;
        }

        // 🔹 Obtener todas las inversiones con relaciones
        public async Task<IEnumerable<Inversion>> ObtenerTodasAsync()
        {
            return await _inversionRepositorio.ObtenerTodasConRelacionAsync();
        }

        // 🔹 Obtener inversión por Id
        public async Task<Inversion> ObtenerPorIdAsync(int id)
        {
            return await _inversionRepositorio.ObtenerPorIdAsync(id);
        }

        // 🔹 Obtener inversiones de un usuario específico
        public async Task<IEnumerable<Inversion>> ObtenerPorUsuarioAsync(int usuarioId)
        {
            if (usuarioId <= 0)
                throw new ArgumentException("UsuarioId no puede ser 0 o negativo");

            return await _inversionRepositorio.ObtenerPorUsuarioAsync(usuarioId);
        }

        // 🔹 Agregar nueva inversión
        public async Task AgregarAsync(Inversion inversion)
        {
            if (inversion.UsuarioId == null || inversion.UsuarioId <= 0)
                throw new Exception("Debe seleccionar un usuario.");
            if (inversion.AccionId == null || inversion.AccionId <= 0)
                throw new Exception("Debe seleccionar una acción.");
            if (inversion.Cantidad <= 0)
                throw new Exception("La cantidad debe ser mayor que 0.");

            var usuario = await _usuarioRepositorio.ObtenerPorIdAsync(inversion.UsuarioId.Value);
            if (usuario == null)
                throw new Exception("El usuario no existe.");

            var accion = await _accionRepositorio.ObtenerPorIdAsync(inversion.AccionId.Value);
            if (accion == null)
                throw new Exception("La acción no existe.");

            inversion.Fecha = DateTime.Now;

            await _inversionRepositorio.AgregarAsync(inversion);
            await _inversionRepositorio.GuardarCambiosAsync();
        }

        // 🔹 Actualizar inversión existente
        public async Task ActualizarAsync(Inversion inversion)
        {
            var existente = await _inversionRepositorio.ObtenerPorIdAsync(inversion.Id);
            if (existente == null)
                throw new Exception("La inversión no existe.");

            if (inversion.UsuarioId == null || inversion.AccionId == null)
                throw new Exception("Usuario y Acción son obligatorios.");
            if (inversion.Cantidad <= 0)
                throw new Exception("La cantidad debe ser mayor que 0.");

            existente.UsuarioId = inversion.UsuarioId.Value;
            existente.AccionId = inversion.AccionId.Value;
            existente.Cantidad = inversion.Cantidad;

            await _inversionRepositorio.ActualizarAsync(existente);
            await _inversionRepositorio.GuardarCambiosAsync();
        }

        // 🔹 Eliminar inversión
        public async Task EliminarAsync(int id)
        {
            var existente = await _inversionRepositorio.ObtenerPorIdAsync(id);
            if (existente == null)
                throw new Exception("La inversión no existe.");

            await _inversionRepositorio.EliminarAsync(id);
            await _inversionRepositorio.GuardarCambiosAsync();
        }
    }
}

