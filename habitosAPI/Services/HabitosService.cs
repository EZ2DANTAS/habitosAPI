using habitosAPI.DTOs;
using habitosAPI.Excepions;
using habitosAPI.Models;
using habitosAPI.Repository.Interfaces;
using habitosAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemTextJsonPatch;

namespace habitosAPI.Services;

public class HabitosService : IHabitosService
{
    private readonly IHabitosRepository _habitosRepository;

    public HabitosService(IHabitosRepository habitosRepository)
    {
        _habitosRepository = habitosRepository;
    }
    public async Task<bool> AtualizarHabitoParcial(int id, JsonPatchDocument<HabitoPatchDto> habitopatchDto)
    {
        var habitos = _habitosRepository.GetById(id);

        if (habitos == null)
            throw new NotFoundExcepion("Nenhum usuario encontrado com esse ID");

        HabitoPatchDto habitoDto = new HabitoPatchDto
        {
            StatusHabitos = habitos.Result.StatusHabitos,
        };

        habitopatchDto.ApplyTo(habitoDto);

        habitos.Result.StatusHabitos = habitoDto.StatusHabitos ?? habitos.Result.StatusHabitos;
        await _habitosRepository.UpdateNoBanco();

        return true;

    }

    public async Task<HabitosModel> CriarHabito(HabitosModel habito)
    {
        if (habito is null)
            throw new NoCreateExcepiton("A criação do Habito não foi efetuada");

        var resultado = await _habitosRepository.Create(habito);
        return resultado;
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
