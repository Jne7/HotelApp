using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace HotelApp.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        // Relación con Cliente
        [Required]
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        // Relación con Habitación
        [Required]
        public int HabitacionId { get; set; }
        public Habitacion? Habitacion { get; set; }

        [Required]
        public DateTime FechaEntrada { get; set; }

        [Required]
        public DateTime FechaSalida { get; set; }
    }
}

