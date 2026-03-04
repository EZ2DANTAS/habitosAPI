using habitosAPI.DTOs;
using habitosAPI.Models;
using SystemTextJsonPatch;

namespace habitosAPI.Services.Interfaces;

public interface IHabitosService
{
    Task< IEnumerable<HabitosModel>> ObterListaHabitos();
    Task<HabitosModel> ObterHabitoPorId(int id);
    Task<bool> AtualizarHabitoParcial(int id ,JsonPatchDocument<HabitoPatchDto> habitoDto);
    Task<HabitosModel> CriarHabito(HabitosModel habito);
}
