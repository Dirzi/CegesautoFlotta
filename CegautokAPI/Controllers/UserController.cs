using CegautokAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CegautokAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpGet("Users")]
        public IActionResult GetAll()
        {
            using (var context = new FlottaContext())
            {
                try
                {
                    List<User> userek = context.Users.ToList();
                    return Ok(userek);
                }
                catch (Exception ex)
                {

                    List<User> valasz = new List<User>();
                    User hiba = new User()
                    {
                        Id = -1,
                        Name = $"Hiba a betöltés során{ex.Message}"

                    };
                    valasz.Add(hiba);
                    return BadRequest(valasz);
                }
            }
        }
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            using (var context = new FlottaContext())
            {
                try
                {
                    User eredemeny = context.Users.FirstOrDefault(u => u.Id == id);
                    if (eredemeny != null)
                        return Ok(eredemeny);
                    else
                    {
                        User hiba = new User()
                        {
                            Id = -1,
                            Name = $"Hiba történt: nincs ilyen azonosítójú felhasználó!"
                        };
                        return NotFound(hiba);
                    }
                      
                }
                catch (Exception ex)
                {
                    User hiba = new User()
                    {
                        Id = -1,
                        Name = $"Hiba történt a betöltés közben: {ex.Message}"
                    };
                    return BadRequest(hiba);
                    

                    
                    
                }
            }
        }
        

    }
}
