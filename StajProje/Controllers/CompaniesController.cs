using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StajProje.Data;

namespace StajProje.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompaniesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CompaniesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var companies = await _db.Companies
                                     .Select(c => new
                                     {
                                         c.Id,
                                         c.Name,
                                         c.Description,
                                         c.CreatedAt
                                     })
                                     .ToListAsync();
            return Ok(companies);
        }
    }
}
