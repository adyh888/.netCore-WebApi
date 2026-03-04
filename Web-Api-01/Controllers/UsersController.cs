using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Web_Api_01.Data;
using Web_Api_01.Models;

namespace Web_Api_01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private ApiDbContext _db;
        private IConfiguration configuration;

        public UsersController(ApiDbContext context,IConfiguration configuration)
        {
            this._db = context;
            this.configuration = configuration;
        }

        //api/users/register
        [HttpPost("[action]")]
        public async Task<IActionResult> Register([FromBody] User user)
        {

            var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Email == user.Email);

            if (existingUser != null)
            {
                return BadRequest("Email already exists");
            }
            //密码哈希化
            user.PasswordHash = new PasswordHasher<User>().HashPassword(user, user.PasswordHash);

            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();
            return Ok(user);

        }

        [HttpPost("[action]")]

        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            //查找用户邮箱
          var currentUser =   await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if(currentUser == null)
            {
                return NotFound("User not found");
            }
         //密码效验
         var passwordHash = new PasswordHasher<User>().VerifyHashedPassword(currentUser, currentUser.PasswordHash, request.Password);
            if(passwordHash == PasswordVerificationResult.Failed)
            {
                return BadRequest("Invalid password");
            }
            //create jwt
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            //Claims
            var claims = new[]
            {
                new Claim(ClaimTypes.Email,request.Email),
                //增加角色
                new Claim(ClaimTypes.Role,currentUser.Role)
            };

            var token = new JwtSecurityToken(issuer: configuration["Jwt:Issuer"], audience: configuration["Jwt:Audience"], claims: claims, expires: DateTime.Now.AddDays(60),signingCredentials:credentials);
            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return new ObjectResult(new
            {
                access_token = jwt,
                token_type = "bearer",
                user_id = currentUser.Id,
                user_name = currentUser.Name,
            });

        }

    }


    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
