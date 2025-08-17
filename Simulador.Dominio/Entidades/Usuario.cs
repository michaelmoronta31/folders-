namespace Simulador.Dominio.Entidades
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public decimal Balance { get; set; }
        public ICollection<Inversion> Inversiones { get; set; } = new List<Inversion>();
    }
}

