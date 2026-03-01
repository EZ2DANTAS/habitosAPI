using habitosAPI.Context;
using habitosAPI.Models;
using habitosAPI.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace habitosAPI.Repository;

public class HabitosRepository : IHabitosRepository
{
    private readonly AppDbContext _context;


    public HabitosRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<HabitosModel> Create(HabitosModel model)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<HabitosModel>> GetAll()
    {
        return await _context.Habitos.ToListAsync();
    }

    public async Task<HabitosModel?> GetById(int id)
    {
        return await _context.Habitos.FirstOrDefaultAsync(x => x.IdHabitos == id);
    }

    public Task<HabitosModel> Update(HabitosModel model)
    {
        throw new NotImplementedException();
    }
}
