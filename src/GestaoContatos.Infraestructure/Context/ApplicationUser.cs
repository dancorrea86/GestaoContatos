using GestaoContato.WebServer.Models;
using Microsoft.AspNetCore.Identity;

namespace GestaoContato.WebServer.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Contato> Contatos { get; set; } = new List<Contato>();
    }

}
