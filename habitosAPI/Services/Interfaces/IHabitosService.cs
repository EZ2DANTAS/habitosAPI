using habitosAPI.Models;

namespace habitosAPI.Services.Interfaces;

public interface IHabitosService
{
    Task< IEnumerable<HabitosModel>> ObterListaHabitos();
    Task<HabitosModel> ObterHabitoPorId(int id);
    Task<HabitosModel> AtualizarHabito(HabitosModel habito);
    Task<HabitosModel> CriarHabito(HabitosModel habito);
}
