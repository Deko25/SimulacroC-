using System.ComponentModel.DataAnnotations;

namespace SimulacroPrueba.Models;

public class Pasajeros
{
    [Key]
    public int Id { get; set; }
    
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
    public string? NombreCompleto { get; set; }
    
    [Required(ErrorMessage = "El número de documento es requerido")]
    [StringLength(20)]
    public string? Documento { get; set; }
    
    [StringLength(15)]
    [Phone(ErrorMessage = "Formato de teléfono inválido")]
    public string? Telefono { get; set; }
    
    [EmailAddress(ErrorMessage = "Formato de correo electrónico inválido")]
    [StringLength(100)]
    public string? Correo { get; set; }

    // Navegación - Un pasajero puede tener múltiples reservas
    public ICollection<ReservasVuelos> ListaReservas { get; set; } = new List<ReservasVuelos>();
}