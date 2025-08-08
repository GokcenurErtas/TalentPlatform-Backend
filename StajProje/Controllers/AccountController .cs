using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using StajProje.Data;
using StajProje.Dtos;
using StajProje.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StajProje.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly UserManager<ApplicationUser> _userMgr;
        private readonly IConfiguration _cfg;
        private readonly RoleManager<IdentityRole<int>> _roleMgr;


        public AccountController(AppDbContext db, UserManager<ApplicationUser> userMgr, IConfiguration cfg, RoleManager<IdentityRole<int>> roleMgr)
        {
            _db = db;
            _userMgr = userMgr;
            _cfg = cfg;
            _roleMgr = roleMgr;
        }

        [HttpPost("register-company")]
        public async Task<IActionResult> RegisterCompany([FromBody] RegisterCompanyDto dto)
        {
            var company = new Company
            {
                Name = dto.CompanyName,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow   

            };
            _db.Companies.Add(company);
            await _db.SaveChangesAsync();

            var user = new ApplicationUser
            {
                UserName = dto.UserEmail,
                Email = dto.UserEmail,
                CompanyId = company.Id
            };
            var result = await _userMgr.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userMgr.AddToRoleAsync(user, "HrDirector");

            return Ok(new
            {
                CompanyId = company.Id,
                UserId = user.Id
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _userMgr.FindByEmailAsync(dto.UserEmail);
            if (user == null || !await _userMgr.CheckPasswordAsync(user, dto.Password))
                return Unauthorized("Geçersiz kullanıcı adı veya şifre.");

            var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        new Claim(JwtRegisteredClaimNames.Email, user.Email!)
    };
            claims.AddRange((await _userMgr.GetRolesAsync(user))
                            .Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiresAt = DateTime.UtcNow.AddHours(2);

            var jwt = new JwtSecurityToken(
                issuer: _cfg["Jwt:Issuer"],
                audience: _cfg["Jwt:Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(jwt),
                expiration = expiresAt
            });
        }

        [HttpPost("register-user")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserDto dto)
        {
           
            var company = await _db.Companies.FindAsync(dto.CompanyId);
            if (company == null)
                return BadRequest($"CompanyId {dto.CompanyId} bulunamadı.");

           
            var user = new ApplicationUser
            {
                UserName = dto.UserEmail,
                Email = dto.UserEmail,
                CompanyId = dto.CompanyId
            };
            var createRes = await _userMgr.CreateAsync(user, dto.Password);
            if (!createRes.Succeeded)
                return BadRequest(createRes.Errors);

            
            if (!await _roleMgr.RoleExistsAsync(dto.Role))
                return BadRequest($"Role '{dto.Role}' tanımlı değil.");
            await _userMgr.AddToRoleAsync(user, dto.Role);

            return Ok(new { user.Id, dto.Role, dto.CompanyId });
        }

        [HttpPost("register-applicant")]
        public async Task<IActionResult> RegisterApplicant([FromBody] RegisterApplicantDto dto)
        {

            var user = new ApplicationUser
            {
                UserName = dto.UserEmail,
                Email = dto.UserEmail,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                CompanyId = null
            };
            var createRes = await _userMgr.CreateAsync(user, dto.Password);
            if (!createRes.Succeeded)
                return BadRequest(createRes.Errors);

            const string role = "Applicant";
            if (!await _roleMgr.RoleExistsAsync(role))
                return StatusCode(500, $"Role '{role}' bulunamadı.");
            await _userMgr.AddToRoleAsync(user, role);

           
            return Ok(new
            {
                message = "Aday kaydı başarılı. Giriş yapıp başvuru yapabilirsiniz.",
                userId = user.Id
            });
        }
    }
}
