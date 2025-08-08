using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StajProje.Data;
using StajProje.Dtos;
using StajProje.Models;

namespace StajProje.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly UserManager<ApplicationUser> _userMgr;

        public ApplicationsController(AppDbContext db, UserManager<ApplicationUser> userMgr)
        {
            _db = db;
            _userMgr = userMgr;
        }

        [HttpGet("all")]
        [Authorize(Roles = "Applicant")]
  
        public async Task<IActionResult> GetAllJobs()
        {
            var list = await _db.JobAds
                                .Select(j => new {
                                    j.Id,
                                    j.Title,
                                    j.Description
                                })
                                .ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> Apply([FromBody] CreateJobApplicationDto dto)
        {
            var user = await _userMgr.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var job = await _db.JobAds.FindAsync(dto.JobAdId);
            if (job == null) return NotFound("JobAd bulunamadı.");

            if (await _db.JobApplications
                         .AnyAsync(a => a.JobAdId == dto.JobAdId && a.ApplicantId == user.Id))
                return BadRequest("Zaten başvurdunuz.");

            // Zorunlu alan kontrolleri
            var fields = await _db.JobAdFormFields
                                  .Where(f => f.JobAdId == dto.JobAdId)
                                  .ToListAsync();
            foreach (var f in fields.Where(f => f.IsRequired))
            {
                if (!dto.Answers.ContainsKey(f.Key) ||
                    string.IsNullOrWhiteSpace(dto.Answers[f.Key]))
                    return BadRequest($"'{f.Label}' zorunlu.");
            }

            var app = new JobApplication
            {
                JobAdId = dto.JobAdId,
                ApplicantId = user.Id,
                AppliedAt = DateTime.UtcNow,
                Status = ApplicationStatus.Pending,
                FormData = System.Text.Json.JsonSerializer.Serialize(dto.Answers)

            };
            _db.JobApplications.Add(app);
            await _db.SaveChangesAsync();

            var answers = dto.Answers.Select(kv => {
                var field = fields.First(f => f.Key == kv.Key);
                return new JobApplicationAnswer
                {
                    ApplicationId = app.Id,
                    FieldId = field.Id,
                    Answer = kv.Value
                };
            });
            _db.JobApplicationAnswers.AddRange(answers);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Başvurunuz alındı.", applicationId = app.Id });
        }






        [HttpGet("myapplications")]
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> GetMyApplications()
        {
            var user = await _userMgr.GetUserAsync(User)!;
            var apps = await _db.JobApplications
                .Where(a => a.ApplicantId == user.Id)
                .Include(a => a.JobAd)
                .Select(a => new {
                    a.Id,
                    a.JobAdId,
                    JobTitle = a.JobAd.Title,
                    a.AppliedAt,
                    a.Status
                })
                .ToListAsync();
            return Ok(apps);
        }



        [HttpGet("myjobs/applicants")]
        [Authorize(Roles = "HrDirector,HrSpecialist")]
        public async Task<IActionResult> GetApplicantsForMyJobs()
        {
            var user = await _userMgr.GetUserAsync(User)!;
            bool isDir = User.IsInRole("HrDirector");

            var myJobs = isDir
                ? _db.JobAds.Where(j => j.CompanyId == user.CompanyId)
                : _db.JobAds.Where(j => j.CreatedByUserId == user.Id.ToString());

            var jobIds = await myJobs.Select(j => j.Id).ToListAsync();

            var result = await _db.JobApplications
                .Where(a => jobIds.Contains(a.JobAdId))
                .Include(a => a.Applicant)
                .Include(a => a.Answers)                   
                    .ThenInclude(ans => ans.Field)
                .Include(a => a.JobAd)                    
                .Select(a => new
                {
                    a.Id,
                    a.JobAdId,
                    JobTitle = a.JobAd.Title,
                    ApplicantName = a.Applicant.FirstName + " " + a.Applicant.LastName,
                    a.AppliedAt,
                    a.Status,
                    Answers = a.Answers.Select(ans => new
                    {
                        ans.Field.Label,
                        ans.Answer
                    })
                })
                .ToListAsync();

            return Ok(result);
        }








        [HttpPut("{applicationId}/status")]
        [Authorize]
        public async Task<IActionResult> UpdateApplicationStatus(int applicationId, [FromQuery] string decision)
        {
            var user = await _userMgr.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var app = await _db.JobApplications
                               .Include(a => a.JobAd)
                               .FirstOrDefaultAsync(a => a.Id == applicationId);
            if (app == null) return NotFound($"Application {applicationId} bulunamadı.");

            if (app.JobAd.CompanyId != user.CompanyId ||
               (User.IsInRole("HrSpecialist") && app.JobAd.CreatedByUserId != user.Id.ToString()))
                return Forbid();

            if (!Enum.TryParse<ApplicationStatus>(decision, true, out var status) ||
                status == ApplicationStatus.Pending)
            {
                return BadRequest("decision parametresi 'Approved' veya 'Rejected' olmalı.");
            }

            app.Status = status;
            await _db.SaveChangesAsync();

            return Ok(new
            {
                message = $"Başvuru {status} olarak güncellendi.",
                applicationId,
                status = status.ToString()
            });
        }

    }
}

