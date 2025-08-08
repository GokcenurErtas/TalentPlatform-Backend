using Microsoft.AspNetCore.Identity;

namespace StajProje.Models
{
    public class ApplicationUser: IdentityUser<int>
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int? CompanyId { get; set; }
        public Company? Company { get; set; }
    }
}
