using System.Text.Json.Serialization;

namespace StajProje.Models
{
    public class JobApplicationAnswer
    {
        public int Id { get; set; }
        public int ApplicationId { get; set; }
        [JsonIgnore] 
        public JobApplication Application { get; set; } = null!;
        public int FieldId { get; set; }
        public JobAdFormField Field { get; set; } = null!;
        public string Answer { get; set; } = null!;
    }
}
