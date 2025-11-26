using CegautokAPI.DTOs;
using CegautokAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CegautokAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {//paraméterként kap egy felh nevet es vissza adja az datbazisban talalhato sot

        [HttpGet("Getsalt")]
        public IActionResult GetSalt(string loginName)
        {
            using (var context = new FlottaContext())
            {
                try
                {
                    User user = context.Users.FirstOrDefault(u => u.LoginName == loginName);
                    if (user == null)
                    {
                        return NotFound("Nincs ilyen felhasználó. ");
                    }
                    return Ok(user.Salt);
                }
                catch (Exception ex)
                {

                    return BadRequest($"Azonosítatlan hiba: {ex.Message}");
                }
            }
        }
        [HttpPost("Login")]
        public IActionResult Login(LoginDTO loginDTO)
        {
            using (var context = new FlottaContext())
            {
                try
                {
                    string doubleHash = Program.CreateSHA256(loginDTO.SentHash);
                    User user = context.Users.FirstOrDefault(u =>
                    u.LoginName == loginDTO.LoginName &&
                    u.Hash == doubleHash &&
                    u.Active);
                    if (user == null)
                    
                       return NotFound("Nincs megfelelő felhasználó. A belépés sikertelen");
                        return Ok("Sikeres bejelentkezés, küldöm a tokent");
                }
                catch (Exception ex)
                {

                    return BadRequest($"Hiba a bejelentkezés során{ex.Message}");
                }
            }
        }
    }
}
