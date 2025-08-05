using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace StajProje.Dtos
{

    public class RegisterUserDto
    {
        [Required]
        public int CompanyId { get; set; }

        [Required, EmailAddress]
        public string UserEmail { get; set; } = null!;

        [Required, MinLength(6)]
        public string Password { get; set; } = null!;

        [Required]
        public string Role { get; set; } = null!;
    }
}
