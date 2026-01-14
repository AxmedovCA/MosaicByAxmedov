using Microsoft.AspNetCore.Identity;

namespace MosaicByAxmedov.Models
{
    public class AppUser : IdentityUser
    {
        public string Fullname { get; set; } = null!;
    }
}
