using System.ComponentModel.DataAnnotations;

namespace GestaoContato.WebServer.Models
{
    public class Contato
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(120, ErrorMessage = "O nome deve ter no máximo 120 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(160, ErrorMessage = "O e-mail deve ter no máximo 160 caracteres.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O telefone é obrigatório.")]
        [StringLength(30, ErrorMessage = "O telefone deve ter no máximo 30 caracteres.")]
        public string Telefone { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "O caminho da imagem deve ter no máximo 500 caracteres.")]
        public string? FotoUrl { get; set; }

        [StringLength(1000, ErrorMessage = "A descrição deve ter no máximo 1000 caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;
    }
}
