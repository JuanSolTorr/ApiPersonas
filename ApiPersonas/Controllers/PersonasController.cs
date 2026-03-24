using ApiPersonas.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiPersonas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonasController : ControllerBase
    {
        private List<Persona> personas;

        public PersonasController()
        {
            this.personas = new List<Persona>()
            {
                new Persona { IdPersona = 1, Nombre = "Juan", Email = "juan@gmail.com", Edad = 22 },
                new Persona { IdPersona = 2, Nombre = "Marcos", Email = "marcos@gmail.com", Edad = 14 },
                new Persona { IdPersona = 3, Nombre = "Pepe", Email = "pepe@gmail.com", Edad = 67 },
                new Persona { IdPersona = 4, Nombre = "Maria", Email = "maria@gmail.com", Edad = 90 }
            };
        }

        [HttpGet]
        public ActionResult<List<Persona>> Get()
        {
            return this.personas;
        }

        [HttpGet("{id}")]
        public ActionResult<Persona> Find(int id)
        {
            return this.personas.FirstOrDefault(z => z.IdPersona == id);
        }
    }
}