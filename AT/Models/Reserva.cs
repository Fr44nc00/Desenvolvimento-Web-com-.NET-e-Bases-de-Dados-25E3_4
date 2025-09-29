using AT.Events;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace AT.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Cliente é obrigatório")]
        public int ClienteId { get; set; }

        [ValidateNever]
        public Cliente Cliente { get; set; } = default!;

        [Required(ErrorMessage = "Pacote é obrigatório")]
        public int PacoteTuristicoId { get; set; }

        [ValidateNever]
        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        public DateTime DataReserva { get; set; }
        public decimal Total { get; set; }

        public static event EventHandler<CapacidadeMaximaAlcancada>? CapacityReached;

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        public static void OnCapacityReached(int pacoteId, int capacidadeMaxima, int totalReservas)
        {
            var handler = CapacityReached;
            handler?.Invoke(null, new CapacidadeMaximaAlcancada(pacoteId, capacidadeMaxima, totalReservas));
        }
    }
}