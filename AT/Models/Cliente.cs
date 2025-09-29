using System.ComponentModel.DataAnnotations;

namespace AT.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [MinLength(3, ErrorMessage = "Nome deve ter ao menos 3 caracteres")]
        public string Nome { get; set; } = default!;

        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; } = default!;

        [Required]
        public Endereco Endereco { get; set; } = new Endereco();

        public List<Reserva> Reservas { get; set; } = new();
    }
}