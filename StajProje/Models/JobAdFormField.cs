using System.Text.Json.Serialization;

namespace StajProje.Models
{
    public enum FormFieldType
    {
        Text,
        TextArea,
        Number,
        Select
    }

    public class JobAdFormField
    {
        public int Id { get; set; }
        public int JobAdId { get; set; }
        public JobAdd JobAd { get; set; } = null!;
        public string Label { get; set; } = null!;  
        public string Key { get; set; } = null!;  
        public bool IsRequired { get; set; }
        public int Order { get; set; }
        public FormFieldType Type { get; set; }
        public string? Options { get; set; }
        [JsonIgnore]  
        public ICollection<JobApplicationAnswer> Answers { get; set; } = new List<JobApplicationAnswer>();
    }
}
