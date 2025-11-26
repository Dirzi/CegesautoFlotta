using CegautokAPI.DTOs;
using CegautokAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CegautokAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class KikuldetesController : ControllerBase
    {
        [HttpGet("Jarmuvek")]
        public IActionResult GetAll()
        {
            using (var context =  new FlottaContext())
                    {
                try
                {
                    List<KikuldJarmu> vallasz = context.Kikuldottjarmus
                        .Include(x => x.Kikuldetes)
                        .Include(x => x.Gepjarmu)
                        .Select(x => new KikuldJarmu()
                        {
                            Cim = x.Kikuldetes.Cim,
                            Datum = x.Kikuldetes.Kezdes,
                            Rendszam = x.Gepjarmu.Rendszam
                        })
                        .ToList();
                    return Ok(vallasz);
                        
                }
                catch (Exception ex)
                {

                    List<KikuldJarmu> valasz = new List<KikuldJarmu>();
                    KikuldJarmu hiba = new KikuldJarmu()
                    {
                        Cim = $"Hiba a kérés teljesítése közben: {ex.Message}"
                    };
                    valasz.Add(hiba);
                    return BadRequest(valasz);
                }
            }
        }
        [HttpGet("Jarmuvek{id}")]
        public IActionResult JarmuSofor(int id)
        {
            using (var contex = new FlottaContext())
            {
                try
                {
                    List<UserJarmuvekDTO> valasz = contex.Kikuldottjarmus
    .Include(k => k.Kikuldetes)
    .Include(k => k.Gepjarmu)
    .Include(k => k.SoforNavigation)
    .Where(k => k.SoforNavigation.Id == id)
    .Select(k => new UserJarmuvekDTO()
    {
        Id = id,
        Name = k.SoforNavigation.Name,
        Kezdes = k.Kikuldetes.Kezdes,
        Rendszam = k.Gepjarmu.Rendszam
    }).
    ToList();
                    return Ok(valasz);

                }
                catch (Exception)
                {

                    throw;
                }
            }
        }
        //Adott id kikuldetesen kik vettek reszt(ki volt a sofor)
        [HttpGet("SoforByKikuldetesId{id}")]
        public IActionResult GetSoforByKikuldId(int id)
        {
            using (var context = new FlottaContext())
            {
                try
                {
                    var Sofor = context.Kikuldottjarmus
                            .Include(j => j.Kikuldetes)
                            .Include(j => j.SoforNavigation)
                            .FirstOrDefault(k => k.Id == id);
                     if (Sofor != null)
                    {
                        string soforNeve = Sofor.SoforNavigation.Name;
                        return Ok(soforNeve);
                    }
                    else
                    {
                        return NotFound("Nem találom a keresett kiküldetést");
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest($"Hiba: {ex.Message}");
                   
                }
            }
        }

    }
}
