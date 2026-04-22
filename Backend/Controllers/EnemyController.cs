using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Backend.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnemyController : ControllerBase
    {
        private static List<Enemy> enemies = new()
        {
            new Enemy{Id = 1, Nombre = "Ogre", Tipo = "Giant", PuntosDeGolpe = 35, ClaseArmadura = 13, ValorDesafio = 1}
        };
        [HttpGet]
        public ActionResult<IEnumerable<Enemy>> GetEnemy()
        {
            return Ok(enemies);
        }
        [HttpPost]
        public ActionResult<Personaje> CrearEnemy(Enemy newEnemy)
        {
            newEnemy.Id = enemies.Any() ? enemies.Max(p => p.Id) + 1 : 1;

            //remplazar al tener DB
            enemies.Add(newEnemy);
            
            return Ok(newEnemy);
        }
    }

}