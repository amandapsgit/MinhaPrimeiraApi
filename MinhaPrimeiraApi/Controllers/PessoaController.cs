using Microsoft.AspNetCore.Mvc;
using MinhaPrimeiraApi.Models;

namespace MinhaPrimeiraApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoaController : ControllerBase
    {
        private static List<Pessoa> pessoas = new List<Pessoa>();

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(pessoas);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Pessoa pessoa)
        {
            pessoas.Add(pessoa);
            return Ok(pessoa);
        }
    }
}