using habitosAPI.Models.Enum;
using System.ComponentModel.DataAnnotations;

namespace habitosAPI.Models;

public class HabitosModel
{

    [Key]
    public int IdHabitos { get; set; }
    public string NomeHabitos { get; set; }
    public StatusHabitosEnum StatusHabitos { get; set; } = StatusHabitosEnum.Pendente;
    public string? ObservacaoHabitos { get; set; }

    public HabitosModel()
    {
    }

    public HabitosModel(int idHabitos, string nomeHabitos, string observacosHabitos)
    {
        IdHabitos = idHabitos;
        NomeHabitos = nomeHabitos;
        ObservacaoHabitos = observacosHabitos;
    }

  
}
