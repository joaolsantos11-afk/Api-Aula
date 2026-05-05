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
    public class AlunoController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>()
        {
            new Aluno
            {
                Id = 1,
                Nome = "João",
                Nota = 8.5,
            },
            new Aluno
            {
                Id = 2,
                Nome = "Maria",
                Nota = 9.0,
            },
        };

        [HttpGet("ObterTodosOsAlunos")]
        public ActionResult<IEnumerable<Aluno>> GetTodos()
        {
            return Ok(alunos);
        }

        [HttpPut("AtualizarOsAlunos/{Nome}")]
        public ActionResult<Aluno> Put(string Nome, Aluno alunoAtualizado)
        {
            var aluno = alunos.FirstOrDefault(a => a.Nome == Nome);
            if (aluno == null)
            {
                return NotFound();
            }

            aluno.Nome = alunoAtualizado.Nome;
            aluno.Nota = alunoAtualizado.Nota;

            return Ok(aluno);
        }

        [HttpDelete("DeletarAlunos/{Nome}")]
        public ActionResult DeletarAluno(string Nome)
        {
            var aluno = alunos.FirstOrDefault(p => p.Nome == Nome);
            if (aluno == null)
            {
                return NotFound();
            }

                alunos.Remove(aluno);
                return NoContent();
        }
        
        [HttpPost("AdicionarAlunos")]    
        public ActionResult<Aluno> AdicionarAlunos(Aluno aluno)
        {
            alunos.Add(aluno);
            return CreatedAtAction(nameof(GetTodos), aluno);
        }
        }
    }

