using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Backend.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonajeController : ControllerBase
    {
        private static List<Personaje> personajes = new()
        {
            new Personaje{Id = 1, Nombre = "Legrand", Raza = "Elf", Clase = "Wizard", Nivel = 17, PuntosDeGolpeMaximos = 120, ClaseArmadura = 13}
        };
        [HttpGet]
        public ActionResult<IEnumerable<Personaje>> GetPersonajes()
        {
            return Ok(personajes);
        }
        [HttpPost]
        public ActionResult<Personaje> CrearPersonaje(Personaje nuevoPersonaje)
        {
            nuevoPersonaje.Id = personajes.Any() ? personajes.Max(p => p.Id) + 1 : 1;

            //remplazar al tener DB
            personajes.Add(nuevoPersonaje);
            
            return Ok(nuevoPersonaje);
        }
    }

}