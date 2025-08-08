using System.ComponentModel.DataAnnotations;

namespace StajProje.Dtos
{
    public class RegisterApplicantDto
    {
        [Required, EmailAddress]
        public string UserEmail { get; set; } = null!;

        [Required, MinLength(6)]
        public string Password { get; set; } = null!;

        [Required]
        public string FirstName { get; set; } = null!;

        [Required]
        public string LastName { get; set; } = null!;
    }
}
