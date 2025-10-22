using System.ComponentModel.DataAnnotations;

namespace SimulacroPrueba.Models;

public class GestionVuelos
{
    [Key]
    public int Id { get; set; }
    
    [Required(ErrorMessage = "El código del vuelo es obligatorio")]
    [StringLength(10, MinimumLength = 3)]
    public string Codigo { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "El origen es requerido")]
    [StringLength(50)]
    public string Origen { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "El destino es requerido")]
    [StringLength(50)]
    public string Destino { get; set; } = string.Empty;
    
    [Required]
    [DataType(DataType.DateTime)]
    public DateTime Salida { get; set; }
    
    [Required]
    [DataType(DataType.DateTime)]
    public DateTime Llegada { get; set; }
    
    [Range(0, 500, ErrorMessage = "Las sillas disponibles deben estar entre 0 y 500")]
    public int SillasDisponible { get; set; }
    
    // Navegación - Un vuelo puede tener múltiples reservas
    public ICollection<ReservasVuelos> ReservasDelVuelo { get; set; } = new List<ReservasVuelos>();
}