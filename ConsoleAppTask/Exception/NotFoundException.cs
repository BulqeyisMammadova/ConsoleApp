namespace ConsoleAppTask.Exception;

public class NotFoundException:ApplicationException
{
    public NotFoundException(string message = "This is not found"):base(message)
    {
        
    }
}
