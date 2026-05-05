using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Aula04.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MensagemController : ControllerBase
    {
        [HttpGet]
        public ActionResult<string> Get()
        {
            return " Bem-vindo à API .NET 8.";
        }
    }
}