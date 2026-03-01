namespace habitosAPI.Excepions;

public class NotFoundExcepion : Exception
{
    public NotFoundExcepion(string mensagem) : base(mensagem)
    {
        
    }
}
