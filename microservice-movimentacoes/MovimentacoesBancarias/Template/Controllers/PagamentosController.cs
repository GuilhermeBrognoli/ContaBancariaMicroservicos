using Microsoft.AspNetCore.Mvc;

namespace Pagamentos
{
    [ApiController]
    [Route("api/[controller]")]
    public class PagamentosController : ControllerBase
    {
        private readonly IServPagamento _servPagamento;

        public PagamentosController(IServPagamento servPagamento)
        {
            _servPagamento = servPagamento;
        }

        [HttpPost("registrar")]
        public IActionResult RegistrarPagamento([FromBody] RegistrarPagamentoDTO pagamentoDto)
        {
            try
            {
                _servPagamento.RegistrarPagamento(pagamentoDto);
                return Ok(new { Mensagem = "Pagamento registrado com sucesso." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Mensagem = ex.Message });
            }
        }

        [HttpGet("listar")]
        public IActionResult BuscarPagamentos()
        {
            try
            {
                return Ok(_servPagamento.BuscarPagamentos());
            }
            catch (Exception ex)
            {
                return BadRequest(new { Mensagem = ex.Message });
            }
        }
    }
}
