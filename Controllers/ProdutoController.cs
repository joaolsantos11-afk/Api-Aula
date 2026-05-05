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
    public class ProdutoController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>() 
        {
            new Produto

            {
                Id = 1,
                Nome = "NoteBook",
                Preco = 3500,
            },
            new Produto
            {
                Id = 2,
                Nome = "Mouse",
                Preco = 350,
            },
        };

        [HttpGet("ObterTodosOsResultados")]
        public ActionResult<IEnumerable<Produto>> GetTodos()
        {
            return Ok(produtos);
        }
        
        [HttpPost("AdicionarProdutos")]
        public ActionResult<Produto> AdicionarProdutos (Produto produto)
        {
            produtos.Add(produto);
            return CreatedAtAction(nameof(GetTodos), produto);
        }

        [HttpPut("AtualizarProdutos/{id}")]
        public ActionResult<Produto> AtualizarProduto(int id, Produto produtoAtualizado)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
            {
                return NotFound();
            }

            produto.Nome = produtoAtualizado.Nome;
            produto.Preco = produtoAtualizado.Preco;

            return Ok(produto);
        }
        [HttpDelete("DeletarProdutos/{id}")]
        public ActionResult DeletarProduto(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
            {
                return NotFound();
            }

            produtos.Remove(produto);
            return NoContent();
        }

    }
}