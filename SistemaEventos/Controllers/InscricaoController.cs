using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaEventos.Aplications.Services;
using SistemaEventos.Domains;
using SistemaEventos.DTOs.InscricaoDto;
using SistemaEventos.Exceptions;

namespace SistemaEventos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InscricaoController : ControllerBase
    {
        private readonly InscricaoService _service;

        public InscricaoController(InscricaoService service)
        {
            _service = service;
        }


        [HttpGet]

        public ActionResult<List<LerInscricaoDTO>> Listar()
        {
            List<Inscricao> inscricoes = _service.Listar();
            return Ok(inscricoes);
        }

        [HttpGet("{id}")]
        public ActionResult<LerInscricaoDTO> ObterPorId(int id)
        {
            LerInscricaoDTO inscricao = _service.ObterPorId(id);

            if (inscricao == null)
            {
                return NotFound();
            }

            return Ok(inscricao);
        }

        [HttpPost]

        public ActionResult Adicionar(CriarInscricaoDTO inscricaoDto)
        {
            try
            {

                _service.Adicionar(inscricaoDto);
                return StatusCode(201);

            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]

        public ActionResult Deletar(int id)
        {
            try
            {
                _service.Deletar(id);
                return NoContent();
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
