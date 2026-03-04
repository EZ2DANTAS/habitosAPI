using habitosAPI.DTOs;
using habitosAPI.Excepions;
using habitosAPI.Models;
using habitosAPI.Models.Enum;
using habitosAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SystemTextJsonPatch;

namespace habitosAPI.Controllers;
[Route("api/[controller]")]
[ApiController]
public class HabitosController : ControllerBase
{

    private readonly IHabitosService _habitosService;

    public HabitosController(IHabitosService habitosService)
    {
        _habitosService = habitosService;
    }

    [HttpGet]
    public async Task<ActionResult<List<HabitosModel>>> GetHabitos()
    {
        try
        {
            var habitos = await _habitosService.ObterListaHabitos();
            return Ok(habitos);

        }
        catch (NotFoundExcepion ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HabitosModel>> GetHabito(int id)
    {
        try
        {
            var habito = await _habitosService.ObterHabitoPorId(id);
            return Ok(habito);
        }
        catch (NotFoundExcepion ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost("Criar")]
    public async Task<ActionResult<HabitosModel>> CreateHabito([FromBody] HabitosModel habito)
    {
        try
        {
            var retornoCriacao = await _habitosService.CriarHabito(habito);
            return CreatedAtAction(
                nameof(GetHabito), 
                new { id = retornoCriacao.IdHabitos},
                retornoCriacao
            );
        }
        catch (NoCreateExcepiton nCex)
        {
            return BadRequest(nCex.Message);
        }
        catch (Exception ex) 
        {
            return BadRequest(ex.Message);
        }

    }

    [HttpPatch("Atualizar")]

    public async Task<ActionResult> ParcialUpdate(int id, [FromBody] JsonPatchDocument<HabitoPatchDto> habitoPatchDto )
    {

        try
        {
            if(habitoPatchDto == null)
               return BadRequest();
            

            var result = await _habitosService.AtualizarHabitoParcial(id, habitoPatchDto);

            if(!result){
                return NotFound();
            }

            return NoContent(); 

        }
        catch (NotFoundExcepion ex) {
        
            return NotFound(ex.Message);
        }
    }

}
