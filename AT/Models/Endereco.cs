using System.ComponentModel.DataAnnotations;

namespace AT.Models
{
    public class Endereco
    {
        [Required(ErrorMessage = "Logradouro é obrigatório")]
        [MinLength(3, ErrorMessage = "Logradouro deve ter ao menos 3 caracteres")]
        public string Logradouro { get; set; } = default!;

        [Required(ErrorMessage = "Cidade é obrigatória")]
        [MinLength(2, ErrorMessage = "Cidade deve ter ao menos 2 caracteres")]
        public string Cidade { get; set; } = default!;

        [Required(ErrorMessage = "Estado é obrigatório")]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "Informe a sigla do estado (2 caracteres)")]
        public string Estado { get; set; } = default!;

        [Required(ErrorMessage = "CEP é obrigatório")]
        [MinLength(8, ErrorMessage = "CEP inválido")]
        public string Cep { get; set; } = default!;
    }
}