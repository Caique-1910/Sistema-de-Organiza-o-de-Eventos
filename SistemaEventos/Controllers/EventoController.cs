using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaEventos.Aplications.Services;
using SistemaEventos.Domains;
using SistemaEventos.DTOs.EventoDto;
using SistemaEventos.Exceptions;
using System.Security.Claims;

namespace SistemaEventos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventoController : ControllerBase
    {
        private readonly EventoService _service;

        public EventoController(EventoService service)
        {
            _service = service;
        }


        [HttpGet]

        public ActionResult<List<LerEventoDTO>> Listar()
        {
            List<Evento> eventos = _service.Listar();
            return Ok(eventos);
        }

        [HttpGet("{id}")]
        public ActionResult<LerEventoDTO> ObterPorId(int id)
        {
            LerEventoDTO evento = _service.ObterPorId(id);

            if (evento == null)
            {
                return NotFound();
            }

            return Ok(evento);
        }

        [HttpPost]
  
        public ActionResult Adicionar(CriarEventoDTO eventoDto) 
        {
            try
            {
                _service.Adicionar(eventoDto); 
                return StatusCode(201); 

            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public ActionResult Atualizar(int id, AtualizarEventoDTO eventoDto)
        {
            try
            {
                _service.Atualizar(id,eventoDto);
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
