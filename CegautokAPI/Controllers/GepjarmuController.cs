using CegautokAPI.DTOs;
using CegautokAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CegautokAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GepjarmuController : ControllerBase
    {
        [HttpGet("Gepjarmu")]
        public IActionResult GetAll()
        {
            using (var context = new FlottaContext())
            {
                try
                {
                    List<Gepjarmu> gepjarmuvek = context.Gepjarmus.ToList();
                    return Ok(gepjarmuvek);
                }
                catch (Exception ex)
                {

                    List<Gepjarmu> valasz = new List<Gepjarmu>();
                    Gepjarmu hiba = new Gepjarmu()
                    {
                        Id = -1,
                        Marka = $"Hiba a betöltés során{ex.Message}"

                    };
                    valasz.Add(hiba);
                    return BadRequest(valasz);
                }
            }
        }

        [HttpGet("GepjarmuId")]
        public IActionResult GetById(int id)
        {
            using (var context = new FlottaContext())
            {
                try
                {
                    Gepjarmu eredmeny = context.Gepjarmus.FirstOrDefault(o => o.Id == id);
                    if (eredmeny != null)
                        return Ok(eredmeny);
                    else
                    {
                        Gepjarmu hiba = new Gepjarmu()
                        {
                            Id = -1,
                            Marka = $"Nincs ilyen azonsoítójú Jármű"
                        };
                        return NotFound(hiba);
                    }
                }
                catch (Exception ex)
                {

                    Gepjarmu hiba = new Gepjarmu()
                    {
                        Id = -1,
                        Marka = $"Hiba a betöltés közben: {ex.Message} "
                    };
                    return BadRequest(hiba);
                }
            }
        }
        [HttpPost("UjJarmu")]
        public IActionResult NewVehicle(Gepjarmu gepjarmu)
        {
            using (var context = new FlottaContext())
            {
                try
                {
                    context.Gepjarmus.Add(gepjarmu);
                    context.SaveChanges();
                    return Ok("Sikeres hozzáadás");

                }
                catch (Exception ex)
                {
                    Gepjarmu hiba2 = new Gepjarmu()
                    {
                        Id = -1,
                        Marka = $"Hiba a hozzáadás közben : {ex.Message}"
                    };
                    return BadRequest(hiba2);
                    throw;
                }

            }

        }
        [HttpPut("ModifyVehicle")]
        public IActionResult ModifyVehicle(Gepjarmu gepjarmu)
        {
            using (var context = new FlottaContext())
            {
                try
                {
                    context.Gepjarmus.Update(gepjarmu);
                   // context.SaveChanges();
                    return Ok("Sikeres módosítás");



                }
                catch (Exception ex)
                {
                    Gepjarmu hiba2 = new Gepjarmu()
                    {
                        Id = -1,
                        Marka = $"Hiba a módosítás közben : {ex.Message}"
                    };
                    return BadRequest(hiba2);
                }
            }

        }
        [HttpDelete("DelUser/{id}")]
        public IActionResult DeleteVehicle(int id)
        {
            using (var context = new FlottaContext())
            {
                try
                {
                    Gepjarmu gepjarmu = context.Gepjarmus.FirstOrDefault(g => g.Id == id);
                    if (gepjarmu == null)
                    {
                        Gepjarmu hiba = new Gepjarmu()
                        {
                            Id = -1,
                            Marka = $"Nincs ilyen ID-jú jármú: {id}"
                        };
                        return NotFound(hiba);
                    }
                    else
                    {
                        context.Gepjarmus.Remove(gepjarmu);
                       // context.SaveChanges();
                        return Ok("Sikeres törlés");

                    }
                }
                catch (Exception ex)
                {
                    Gepjarmu hiba2 = new Gepjarmu()
                    {
                        Id = -1,
                        Marka = $"Hiba a törlés közben : {ex.Message}"
                    };
                    return BadRequest(hiba2);
                }
            }

        }
        [HttpGet("{id}/Hasznalat")]
        public IActionResult GetHasznalatById(int id)
        {
            using (var context = new FlottaContext())
            {
                try
                {
                    List<JarmuHasznalatDTO> valasz = context.Kikuldottjarmus
    .Include(k => k.Kikuldetes)
    .Include(k => k.Gepjarmu)
    .Where(j => j.GepjarmuId == id)
    .Select(j => new JarmuHasznalatDTO()
    {
        Id = id,
        Rendszam = j.Gepjarmu.Rendszam,
        Kezdes = j.Kikuldetes.Kezdes,
        Befejezes = j.Kikuldetes.Befejezes
    })
    .OrderBy(j => j.Kezdes)
    .ToList();
                    return Ok(valasz);
                }
                catch (Exception)
                {

                    List<JarmuHasznalatDTO> valasz = new List<JarmuHasznalatDTO>() { new()
                    {
                        Id = -1,
                        Rendszam = "Hiba" } };
                    return BadRequest(valasz);
                }
            }
        }
        [HttpGet("Sofor")]
        public IActionResult GetSofor()
        {
            using (var context = new FlottaContext())
            {
                try
                {
                    List<SoforDTO> valasz = context.Kikuldottjarmus
                        .Include(j => j.Gepjarmu)
                            .Include(j => j.SoforNavigation)
                            .GroupBy(j => new { rsz = j.Gepjarmu.Rendszam, so = j.SoforNavigation.Name })
                            .Select(elem => new SoforDTO()
                            {
                                rendszam = elem.Key.rsz,
                                soforNev = elem.Key.so,
                                Darab = elem.Count()
                            }
                            )
                            .ToList();
                    return Ok(valasz);
                }
                catch (Exception)
                {

                    List<SoforDTO> valasz = new List<SoforDTO>() { new(){
                    rendszam = "Hiba" } };
                    return BadRequest();
                    
                }
            }
        }
        


    }
}
