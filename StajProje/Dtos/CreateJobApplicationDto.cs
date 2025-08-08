using System.ComponentModel.DataAnnotations;

namespace StajProje.Dtos
{
    public class CreateJobApplicationDto
    {
        [Required]
        public int JobAdId { get; set; }

        [Required]
        public Dictionary<string, string> Answers { get; set; }
           = new Dictionary<string, string>();

    }
}
