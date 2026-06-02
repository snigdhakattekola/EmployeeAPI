using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace EmployeeAPI.Controllers
{
   
       
        [Route("api/[controller]")]
        [ApiController]
        public class AuthController : ControllerBase
        {
            private readonly IMongoCollection<User> _users;

            public AuthController(IMongoDatabase database)
            {
                _users = database.GetCollection<User>("Users");
            }

            [HttpPost("register")]
            public IActionResult Register(User user)
            {
                var existingUser =
                    _users.Find(x => x.EmpId == user.EmpId).FirstOrDefault();

                if (existingUser != null)
                {
                    return BadRequest("User already exists");
                }

                user.Password =
                    BCrypt.Net.BCrypt.HashPassword(user.Password);

                _users.InsertOne(user);

                return Ok("User Registered Successfully");
            }

            [HttpPost("login")]
            public IActionResult Login(LoginModel login)
            {
                var user =
                    _users.Find(x => x.EmpId == login.EmpId).FirstOrDefault();

                if (user == null)
                {
                    return Unauthorized("Invalid Employee Id");
                }

                bool isPasswordValid =
                    BCrypt.Net.BCrypt.Verify(
                        login.Password,
                        user.Password);

                if (!isPasswordValid)
                {
                    return Unauthorized("Invalid Password");
                }

                var token = GenerateJwtToken(user);

                return Ok(new { token });
            }

            private string GenerateJwtToken(User user)
            {
                var claims = new[]
                {
                new Claim(ClaimTypes.Name, user.EmpName),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("EmpId", user.EmpId)
            };

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        "THIS_IS_MY_SUPER_SECRET_KEY_1234567890"));

                var creds =
                    new SigningCredentials(
                        key,
                        SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    claims: claims,
                    expires: DateTime.Now.AddHours(1),
                    signingCredentials: creds);

                return new JwtSecurityTokenHandler()
                    .WriteToken(token);
            }
        }
    }


