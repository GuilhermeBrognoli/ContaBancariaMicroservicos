using ContaBancaria.DTO;
using ContaBancaria.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace ContaBancaria.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PagamentosController : ControllerBase
    {
        private readonly ServPagamentos _servPagamentos;

        public PagamentosController(ServPagamentos servPagamentos)
        {
            _servPagamentos = servPagamentos;
        }

        [HttpPost("registrar")]
        public IActionResult RegistrarPagamento([FromBody] PagamentoDTO dto)
        {
            try
            {
                return Ok(_servPagamentos.RegistrarPagamento(dto));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("listar")]
        public IActionResult ListarPagamentos()
        {
            return Ok(_servPagamentos.ListarPagamentos());
        }
    }
}
