namespace ConsoleAppTask.Exception;

public class AlreadyException:ApplicationException
{
    public AlreadyException(string message = "This class is already") : base(message)
    {
        
    }
}
