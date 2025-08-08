namespace StajProje.Dtos
{
    public class JobApplicationDto
    {
        public int Id { get; set; }
        public int JobAdId { get; set; }
        public string JobTitle { get; set; } = null!;
        public DateTime AppliedAt { get; set; }
    }
}
