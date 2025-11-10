namespace ConsoleAppTask.Exception;

public class ClassRoomException:ApplicationException
{
    public ClassRoomException(string message="This class is fulled"):base(message)
    {
        
    }
}
