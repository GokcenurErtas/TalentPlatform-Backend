namespace StajProje.Dtos
{
    public class RegisterCompanyDto
    {
        public string CompanyName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string UserEmail { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
