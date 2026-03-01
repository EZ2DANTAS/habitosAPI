using habitosAPI.Excepions;
using habitosAPI.Models;
using habitosAPI.Repository.Interfaces;
using habitosAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace habitosAPI.Services;

public class HabitosService : IHabitosService
{
    private readonly IHabitosRepository _habitosRepository;

    public HabitosService(IHabitosRepository habitosRepository)
    {
        _habitosRepository = habitosRepository;
    }

    public Task<HabitosModel> AtualizarHabito(HabitosModel habito)
    {
        throw new NotImplementedException();
    }

    public Task<HabitosModel> CriarHabito(HabitosModel hatbito)
    {
        throw new NotImplementedException();
    }

    public async Task<HabitosModel> ObterHabitoPorId(int id)
    {
        var habito = await _habitosRepository.GetById(id);

        if (habito == null)
            throw new NotFoundExcepion("Nenhum habito encontrado com esse ID");

        return habito;
    }

    public async Task<IEnumerable<HabitosModel>> ObterListaHabitos()
    {
        var habitos = await _habitosRepository.GetAll();

        if(habitos == null)
            throw new NotFoundExcepion("Dados não encontrados");
        
        return habitos;
    }
}
