using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StajProje.Data;
using StajProje.Dtos;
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
                                UserManager<ApplicationUser> userMgr)  
        {
            _db = db;
            _userMgr = userMgr;
        }

        [HttpGet]
        [Authorize(Roles = "Applicant,HrDirector,HrSpecialist")]
        public async Task<IActionResult> GetAll()
        {
            var user = await _userMgr.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            if (User.IsInRole("Applicant"))
            {
                var allAds = await _db.JobAds.ToListAsync();
                return Ok(allAds);
            }

            var list = await _db.JobAds
                                .Where(j => j.CompanyId == user.CompanyId)
                                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("my")]
        [Authorize(Roles = "HrSpecialist,HrDirector")]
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

        [HttpGet("company/{companyId}")]
        [Authorize(Roles = "HrDirector,HrSpecialist,Applicant")]
        public async Task<IActionResult> GetCompanyJobAds(int companyId)
        {
            var ads = await _db.JobAds
                .Where(j => j.CompanyId == companyId)
                .ToListAsync();

            return Ok(ads);
        }

        [HttpPost]
        [Authorize(Roles = "HrDirector,HrSpecialist")]
        public async Task<IActionResult> Create([FromBody] CreateJobAdDto dto)
        {
            var user = await _userMgr.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var job = new JobAdd
            {
                Title = dto.Title,
                Description = dto.Description,
                CreatedByUserId = user.Id.ToString(),
                CompanyId = user.CompanyId!.Value
            };
            _db.JobAds.Add(job);
            await _db.SaveChangesAsync();

            var fields = dto.FormFields.Select(f => new JobAdFormField
            {
                JobAdId = job.Id,
                Label = f.Label,
                Key = f.Key,
                IsRequired = f.IsRequired,
                Order = f.Order,
                Type = f.Type,
                Options = f.Options
            });
            _db.JobAdFormFields.AddRange(fields);
            await _db.SaveChangesAsync();

            return Ok(new { message = "İlan oluşturuldu", jobId = job.Id });
        }

        [HttpGet("{jobAdId}/formfields")]
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> GetFormFields(int jobAdId)
        {
            var fields = await _db.JobAdFormFields
                                 .Where(f => f.JobAdId == jobAdId)
                                 .OrderBy(f => f.Order)
                                 .Select(f => new
                                 {
                                     f.Id,
                                     f.Label,
                                     f.Key,
                                     f.IsRequired,
                                     f.Type,
                                     Options = f.Options == null
                                         ? null
                                         : f.Options.Split(',', StringSplitOptions.TrimEntries)
                                 })
                                 .ToListAsync();

            if (!fields.Any())
                return NotFound($"JobAd {jobAdId} için form alanı bulunamadı.");

            return Ok(fields);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "HrDirector,HrSpecialist")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateJobAdDto updatedDto)
        {
            var user = await _userMgr.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var existing = await _db.JobAds.FindAsync(id);
            if (existing == null)
                return NotFound();

            if (User.IsInRole("HrDirector") && existing.CompanyId != user.CompanyId)
                return Forbid();

            if (User.IsInRole("HrSpecialist") && existing.CreatedByUserId != user.Id.ToString())
                return Forbid();

            existing.Title = updatedDto.Title;
            existing.Description = updatedDto.Description;

            var existingFields = await _db.JobAdFormFields
                                          .Where(f => f.JobAdId == id)
                                          .ToListAsync();

            foreach (var fieldDto in updatedDto.FormFields)
            {
                var match = existingFields.FirstOrDefault(f =>
                    f.Label == fieldDto.Label && f.Key == fieldDto.Key);

                if (match != null)
                {
                    match.IsRequired = fieldDto.IsRequired;
                    match.Order = fieldDto.Order;
                    match.Type = fieldDto.Type;
                    match.Options = fieldDto.Options;
                }
                else
                {
                    var newField = new JobAdFormField
                    {
                        JobAdId = id,
                        Label = fieldDto.Label,
                        Key = fieldDto.Key,
                        IsRequired = fieldDto.IsRequired,
                        Order = fieldDto.Order,
                        Type = fieldDto.Type,
                        Options = fieldDto.Options
                    };
                    _db.JobAdFormFields.Add(newField);
                }
            }

            await _db.SaveChangesAsync();

            return Ok(new { message = "İlan ve form alanları başarıyla güncellendi" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "HrDirector,HrSpecialist")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userMgr.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var existing = await _db.JobAds.FindAsync(id);
            if (existing == null)
                return NotFound();

            if (User.IsInRole("HrDirector") && existing.CompanyId != user.CompanyId)
                return Forbid();

            if (User.IsInRole("HrSpecialist") && existing.CreatedByUserId != user.Id.ToString())
                return Forbid();

            var fields = await _db.JobAdFormFields
                                  .Where(f => f.JobAdId == id)
                                  .ToListAsync();

            foreach (var field in fields)
            {
                var answers = _db.JobApplicationAnswers
                                 .Where(a => a.FieldId == field.Id);
                _db.JobApplicationAnswers.RemoveRange(answers);
            }

            _db.JobAdFormFields.RemoveRange(fields);
            _db.JobAds.Remove(existing);

            await _db.SaveChangesAsync();

            return Ok(new
            {
                message = "Job ad deleted successfully",
                deletedId = id
            });
        }

        [HttpDelete("applications/{id}")]
        [Authorize(Roles = "HrDirector,HrSpecialist")]
        public async Task<IActionResult> DeleteApplication(int id)
        {
            var user = await _userMgr.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var application = await _db.JobApplications
                                       .Include(a => a.JobAd)
                                       .FirstOrDefaultAsync(a => a.Id == id);
            if (application == null)
                return NotFound("Başvuru bulunamadı");

            if (User.IsInRole("HrDirector") && application.JobAd.CompanyId != user.CompanyId)
                return Forbid();

            if (User.IsInRole("HrSpecialist") && application.JobAd.CreatedByUserId != user.Id.ToString())
                return Forbid();

            var answers = _db.JobApplicationAnswers
                             .Where(a => a.ApplicationId == id);
            _db.JobApplicationAnswers.RemoveRange(answers);

            _db.JobApplications.Remove(application);

            await _db.SaveChangesAsync();

            return Ok(new { message = "Başvuru silindi", deletedId = id });
        }
    }
}




