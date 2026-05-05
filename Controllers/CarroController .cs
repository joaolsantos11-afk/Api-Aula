using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Aula04.Models;

namespace Aula04.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarroController : ControllerBase
    {
        private static List<Carro> carros = new List<Carro>()
        {
            new Carro
            {
                Id = 1,
                Nome = "Fusca",
                Preco = 20000,
                Marca = "Volkswagen"
            },
            new Carro
            {
                Id = 2,
                Nome = "Civic",
                Preco = 90000,
                Marca = "Honda"
            },
            new Carro
            {
                Id = 2,
                Nome = "Ka",
                Preco = 35000,
                Marca = "Ford"
            },
        };

        [HttpGet("ObterTodosOsCarros")]
        public ActionResult<IEnumerable<Carro>> GetTodos()
        {
            return Ok(carros);
        }
    }
}
