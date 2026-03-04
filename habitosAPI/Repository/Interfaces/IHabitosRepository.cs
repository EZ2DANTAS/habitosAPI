using habitosAPI.Models;
using SystemTextJsonPatch;

namespace habitosAPI.Repository.Interfaces;

public interface IHabitosRepository
{
    Task<IEnumerable<HabitosModel>> GetAll();
    Task<HabitosModel> GetById(int id);
    Task<HabitosModel> Update(int id,HabitosModel model);
    Task<HabitosModel> Create(HabitosModel model);
    Task UpdateNoBanco();
}

