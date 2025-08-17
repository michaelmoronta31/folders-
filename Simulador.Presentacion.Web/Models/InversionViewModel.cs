using Microsoft.AspNetCore.Mvc.Rendering;
using Simulador.Dominio.Entidades;
using System.Collections.Generic;

namespace Simulador.Presentacion.Web.Models
{
    public class InversionViewModel
    {
        public Inversion NuevaInversion { get; set; }
        public SelectList Usuarios { get; set; }
        public SelectList Acciones { get; set; }
        public IEnumerable<Inversion> ListaInversiones { get; set; }
        public string Mensaje { get; set; }
    }
}
