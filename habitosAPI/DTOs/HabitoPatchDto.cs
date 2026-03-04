using habitosAPI.Models.Enum;

namespace habitosAPI.DTOs;

public class HabitoPatchDto
{
    public StatusHabitosEnum? StatusHabitos { get; set; }
}
