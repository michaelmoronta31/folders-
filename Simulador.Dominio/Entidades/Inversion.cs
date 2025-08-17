using System;
using System.ComponentModel.DataAnnotations;

namespace Simulador.Dominio.Entidades
{
    public class Inversion
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un usuario")]
        public int? UsuarioId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una acción")]
        public int? AccionId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0")]
        public int Cantidad { get; set; }

        public DateTime Fecha { get; set; }

        public Usuario Usuario { get; set; }
        public Accion Accion { get; set; }
    }
}
