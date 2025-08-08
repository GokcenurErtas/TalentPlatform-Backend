using System.ComponentModel.DataAnnotations;

namespace StajProje.Dtos
{
    public class CreateJobAdDto
    {
        [Required]
        public string Title { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        public List<FormFieldDto> FormFields { get; set; } = new();
    }
}
