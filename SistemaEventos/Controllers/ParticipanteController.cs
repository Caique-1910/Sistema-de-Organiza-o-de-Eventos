using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaEventos.Aplications.Services;
using SistemaEventos.DTOs.PalestranteDto;
using SistemaEventos.DTOs.ParticipanteDto;
using SistemaEventos.Exceptions;

namespace SistemaEventos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParticipanteController : ControllerBase
    {
        private readonly ParticipanteService _service;

        public ParticipanteController(ParticipanteService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<LerParticipanteDTO>> Listar()
        {
            List<LerParticipanteDTO> participantes = _service.Listar();
            return Ok(participantes);
        }


        [HttpGet("{id}")]
        public ActionResult<LerParticipanteDTO> ObterPorId(int id)
        {
            LerParticipanteDTO participante = _service.ObterPorId(id);

            if (participante == null)
            {
                return NotFound();
            }

            return Ok(participante);
        }

        [HttpPost]

        public ActionResult<LerParticipanteDTO> Adicionar(CriarParticipanteDTO participanteDto)
        {
            try
            {
                _service.Adicionar(participanteDto);
                return StatusCode(201);

            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]

        public ActionResult<LerParticipanteDTO> Atualizar(int id ,AtualizarParticipanteDTO participanteDto)
        {
            try
            {
                _service.Atualizar(id, participanteDto);
                return NoContent();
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
