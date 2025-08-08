using Microsoft.VisualBasic.FileIO;
using StajProje.Models;
using System.ComponentModel.DataAnnotations;

namespace StajProje.Dtos
{
    public class FormFieldDto
    {
        [Required]
        public string Label { get; set; } = null!; 

        [Required]
        public string Key { get; set; } = null!; 

        public bool IsRequired { get; set; }

        public int Order { get; set; }

        [Required]
        public FormFieldType Type { get; set; }          

        public string? Options { get; set; }
    }
}
