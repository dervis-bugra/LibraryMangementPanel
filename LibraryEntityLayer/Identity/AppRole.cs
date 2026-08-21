using Microsoft.AspNetCore.Identity;

namespace Library.EntityLayer.Identity
{
    public class AppRole : IdentityRole<int>
    {
        public string? Description { get; set; }
    }
}
