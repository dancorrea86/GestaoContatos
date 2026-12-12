namespace GestaoContato.WebServer.Models
{
    public class Contato
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Telefone { get; set; } = string.Empty;
    }
}
