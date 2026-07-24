using LibraryAPIBusinessLayer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using LibraryApi.Models;
using System.Text;

namespace LibraryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
           
            //======================== Employees ========================

            var employee = BusinessLayer.Employees.GetAllEmployees()
                .FirstOrDefault(e => e.Email == request.Email);

            if (employee != null)
            {
                bool isValidPassword =
                    BCrypt.Net.BCrypt.Verify(request.Password, employee.PasswordHash);

                if (!isValidPassword)
                    return Unauthorized("Invalid credentials");

                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
                    new Claim(ClaimTypes.Email, employee.Email),
                    new Claim(ClaimTypes.Role, "Employee")
                };

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes("THIS_IS_A_VERY_SECRET_KEY_123456"));

                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: "LibraryApi",
                    audience: "LibraryApiUsers",
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(30),
                    signingCredentials: creds
                );

                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token)
                });
            }

            //======================== Members ========================

            var member = BusinessLayer.Members.GetAllMembers()
                .FirstOrDefault(m => m.Email == request.Email);

            if (member != null)
            {
                bool isValidPassword =
                    BCrypt.Net.BCrypt.Verify(request.Password, member.PasswordHash);

                if (!isValidPassword)
                    return Unauthorized("Invalid credentials");

                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, member.Id.ToString()),
                    new Claim(ClaimTypes.Email, member.Email),
                    new Claim(ClaimTypes.Role, "Member")
                };

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes("THIS_IS_A_VERY_SECRET_KEY_123456"));

                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: "LibraryApi",
                    audience: "LibraryApiUsers",
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(30),
                    signingCredentials: creds
                );

                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token)
                });
            }

            return Unauthorized("Invalid credentials");


        }
    }

}
