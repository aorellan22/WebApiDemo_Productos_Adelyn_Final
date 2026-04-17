using System.ComponentModel.DataAnnotations;

public class Productos_Adelyn
{
    [Key]
    public int IdProducto { get; set; }

    public string NombreProducto { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string Estado { get; set; }
}
