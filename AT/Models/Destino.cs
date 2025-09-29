using System.ComponentModel.DataAnnotations;

namespace AT.Models
{
    public class Destino
    {
        public int Id { get; set; }
        [Required, MinLength(2, ErrorMessage = "Nome deve ter ao menos 2 caracteres")]
        public string Nome { get; set; } = default!;

        [Required, MinLength(2, ErrorMessage = "País deve ter ao menos 2 caracteres")]
        public string Pais { get; set; } = default!;

        public List<PacoteDestino> PacoteDestinos { get; set; } = new();

    }
}
