using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aula04.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aula04.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LivroController : ControllerBase
    {

        [HttpGet]
        public ActionResult<string> Get()
        {
            return "Clean Code, Dom Casmurro, O Hobbit";

        }
    }
}