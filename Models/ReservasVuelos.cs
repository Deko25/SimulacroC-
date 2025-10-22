using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimulacroPrueba.Models;

public class ReservasVuelos
{
    [Key]
    public int Id { get; set; }
    
    // Clave foránea hacia Pasajeros
    [Required]
    public int PasajeroId { get; set; }
    
    // Clave foránea hacia GestionVuelos
    [Required]
    public int VueloId { get; set; }
    
    [Required]
    [StringLength(10)]
    public string NumeroAsiento { get; set; } = string.Empty;
    
    [Required]
    [DataType(DataType.DateTime)]
    public DateTime FechaReserva { get; set; }
    
    [StringLength(20)]
    public string EstadoReserva { get; set; } = "Confirmada";
    
    // Propiedades de navegación
    [ForeignKey("PasajeroId")]
    public Pasajeros? DatosPasajero { get; set; }
    
    [ForeignKey("VueloId")]
    public GestionVuelos? DatosVuelo { get; set; }
}