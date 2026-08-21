using Microsoft.AspNetCore.Identity;

namespace Library.EntityLayer.Identity
{
    public class AppUser : IdentityUser<int>
    {
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? ImageUrl { get; set; }
    }
}
