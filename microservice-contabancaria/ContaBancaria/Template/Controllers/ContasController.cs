using ContaBancaria.DTO;
using Microsoft.AspNetCore.Mvc;
using Servicos;

namespace ContaBancaria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContasController : ControllerBase
    {
        private readonly ContaDomain _contaDomain;

        public ContasController(ContaDomain contaDomain)
        {
            _contaDomain = contaDomain;
        }

        [HttpPost]
        public IActionResult Inserir(InserirContaDTO dadosDaInsercao)
        {
            try
            {
                _contaDomain.Inserir(dadosDaInsercao);
                return Ok("Conta inserida com sucesso");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult Alterar([FromRoute] int id, [FromBody] EditarContaDTO dadosDaAlteracao)
        {
            try
            {
                _contaDomain.Alterar(id, dadosDaAlteracao);
                return Ok("Conta alterada com sucesso");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        public IActionResult BuscarContas()
        {
            try
            {
                return Ok(_contaDomain.BuscarContas());
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult BuscarPorId([FromRoute] int id)
        {
            try
            {
                return Ok(_contaDomain.BuscarPorId(id));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("{id}/inativar")]
        public IActionResult Inativar([FromRoute] int id)
        {
            try
            {
                _contaDomain.Inativar(id);
                return Ok("Conta inativada com sucesso");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("{id}/saldo")]
        public IActionResult AlterarSaldo([FromRoute] int id, [FromBody] AlterarSaldoDTO dadosDaAlteracao)
        {
            try
            {
                return Ok(_contaDomain.AlterarSaldo(id, dadosDaAlteracao));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
