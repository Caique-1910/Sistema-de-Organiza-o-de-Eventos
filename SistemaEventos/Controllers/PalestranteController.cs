using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaEventos.Aplications.Services;
using SistemaEventos.Domains;
using SistemaEventos.DTOs.EventoDto;
using SistemaEventos.DTOs.PalestranteDto;
using SistemaEventos.Exceptions;

namespace SistemaEventos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PalestranteController : ControllerBase
    {
        private readonly PalestranteService _service;

        public PalestranteController(PalestranteService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<LerPalestranteDTO>> Listar()
        {
            List<Palestrante> palestrantes = _service.Listar();
            return Ok(palestrantes);
        }


        [HttpGet("{id}")]
        public ActionResult<LerPalestranteDTO> ObterPorId(int id)
        {
            LerPalestranteDTO palestrante = _service.ObterPorId(id);

            if (palestrante == null)
            {
                return NotFound();
            }

            return Ok(palestrante);
        }

        [HttpPost]

        public ActionResult Adicionar(CriarPalestranteDTO palestranteDto)
        {
            try
            {
                _service.Adicionar(palestranteDto);
                return StatusCode(201);

            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]

        public ActionResult Atualizar(int id, AtualizarPalestranteDTO palestranteDto)
        {
            try
            {
                _service.Atualizar(id, palestranteDto);
                return NoContent();
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]

        public ActionResult Excluir(int id)
        {
            try
            {
                _service.Excluir(id);
                return NoContent();
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
