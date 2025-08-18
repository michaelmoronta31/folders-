

namespace Simulador.Dominio.Entidades;

public class InversionDTO
{
    public int Id { get; set; }          
    public int UsuarioId { get; set; }
    public int AccionId { get; set; }
    public int Cantidad { get; set; }
    public DateTime Fecha { get; set; }
}

public class EliminarDTO
{
    public int Id { get; set; }
}