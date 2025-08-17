namespace Simulador.Dominio.Entidades
{
    public class Accion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal PrecioActual { get; set; }
        public string Ticker { get; set; }
        public ICollection<Inversion> Inversiones { get; set; } = new List<Inversion>();
    }
}
