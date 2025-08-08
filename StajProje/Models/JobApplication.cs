using System.Text.Json.Serialization;

namespace StajProje.Models
{
    public class JobApplication
    {
        public int Id { get; set; }
        public int JobAdId { get; set; }
        public JobAdd JobAd { get; set; } = null!;
        public int ApplicantId { get; set; }
        public ApplicationUser Applicant { get; set; } = null!;
        public DateTime AppliedAt { get; set; }

        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
        public string? FormData { get; set; }
        [JsonIgnore] 
        public ICollection<JobApplicationAnswer> Answers { get; set; } = new List<JobApplicationAnswer>();

    }
    public enum ApplicationStatus
    {
        Pending,
        Approved,
        Rejected
    }
}
