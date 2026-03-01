using habitosAPI.Excepions;
using habitosAPI.Models;
using habitosAPI.Models.Enum;
using habitosAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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

}
