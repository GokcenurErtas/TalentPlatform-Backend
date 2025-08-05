using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StajProje.Data;
using StajProje.Models;

namespace StajProje.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]  

    public class JobAdsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly UserManager<ApplicationUser> _userMgr;

        public JobAdsController(AppDbContext db,
                                      UserManager<ApplicationUser> userMgr)  // ← parametreye ekleyin
        {
            _db = db;
            _userMgr = userMgr;
        }

        [HttpGet]
        [Authorize(Policy = "HrDirectorOnly")]
        public async Task<IActionResult> GetAll()
        {
            var user = await _userMgr.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var list = await _db.JobAds
                                .Where(j => j.CompanyId == user.CompanyId)
                                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("my")]
        [Authorize(Policy = "HrSpecialistOnly")]
        public async Task<IActionResult> GetMine()
        {
            var user = await _userMgr.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var mine = await _db.JobAds
                                .Where(j => j.CreatedByUserId == user.Id.ToString())
                                .ToListAsync();
            return Ok(mine);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] JobAdd dto)
        {
            var user = await _userMgr.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            dto.CreatedByUserId = user.Id.ToString();
            dto.CompanyId = user.CompanyId;

            _db.JobAds.Add(dto);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = dto.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] JobAdd updatedDto)
        {
            var user = await _userMgr.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var existing = await _db.JobAds.FindAsync(id);
            if (existing == null)
                return NotFound();

            // Yetki kontrolü
            if (User.IsInRole("HrDirector"))
            {
                // Director, kendi şirketi dışındaki ilanları güncelleyemez
                if (existing.CompanyId != user.CompanyId)
                    return Forbid();
            }
            else if (User.IsInRole("HrSpecialist"))
            {
                // Specialist, sadece kendi oluşturduklarını güncelleyebilir
                if (existing.CreatedByUserId != user.Id.ToString())
                    return Forbid();
            }
            else
            {
                return Forbid();
            }

            existing.Title = updatedDto.Title;
            existing.Description = updatedDto.Description;
            // ... eğer başka alanlar varsa onlar da burada...

            await _db.SaveChangesAsync();
            return Ok();

        }

        // DELETE: api/jobads/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userMgr.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var existing = await _db.JobAds.FindAsync(id);
            if (existing == null)
                return NotFound();

            // Yetki kontrolü
            if (User.IsInRole("HrDirector"))
            {
                if (existing.CompanyId != user.CompanyId)
                    return Forbid();
            }
            else if (User.IsInRole("HrSpecialist"))
            {
                if (existing.CreatedByUserId != user.Id.ToString())
                    return Forbid();
            }
            else
            {
                return Forbid();
            }

            _db.JobAds.Remove(existing);
            await _db.SaveChangesAsync();

            // 200 dönecek şekilde Ok() kullan
            return Ok(new
            {
                message = "Job ad deleted successfully",
                deletedId = id
            });
        }

    }
}

