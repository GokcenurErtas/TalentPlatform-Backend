using Microsoft.AspNetCore.Identity;

namespace StajProje.Models
{
    public class ApplicationUser: IdentityUser<int>
    {
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
    }
}
