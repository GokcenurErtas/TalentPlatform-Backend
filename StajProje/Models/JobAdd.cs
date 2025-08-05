namespace StajProje.Models
{
    public class JobAdd
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int CompanyId { get; set; }
        public string CreatedByUserId { get; set; } = null!;  
    }
}
