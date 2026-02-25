using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Task_Manager.Models;

namespace Task_Manager.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly string _key = "This_is_secret_key_12345";
        [HttpPost("login")]
        public IActionResult Login(LoginModel model)
        {
            string role = "";
            if((model.UserName!="admin" && model.Password!="123456")||(model.UserName!="User" && model.Password!="1234567"))
            {
                return Unauthorized();
            }
            if(model.UserName=="admin")
            {
                role = "Admin";
            }
            else
            {
                role = "User";
            }
            var claims = new List<Claim>();
            {
                new Claim(ClaimTypes.Name, model.UserName);
                new Claim(ClaimTypes.Role, role);
            };
            if(role=="Admin")
            {
                claims.Add(new Claim("Permission", "Tasks.View"));
                claims.Add(new Claim("Permission", "Tasks.Create"));
                claims.Add(new Claim("Permission", "Tasks.Delete"));
            }
            else
            {
                claims.Add(new Claim("Permission", "Tasks.View"));
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials:creds);

            return Ok(new
            {
                token=new JwtSecurityTokenHandler().WriteToken(token)
            });
        }
    }
}
