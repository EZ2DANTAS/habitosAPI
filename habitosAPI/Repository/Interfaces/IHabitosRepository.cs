using habitosAPI.Models;

namespace habitosAPI.Repository.Interfaces;

public interface IHabitosRepository
{
    Task<IEnumerable<HabitosModel>> GetAll();
    Task<HabitosModel> GetById(int id);
    Task<HabitosModel> Update(HabitosModel model);
    Task<HabitosModel> Create(HabitosModel model);
}
