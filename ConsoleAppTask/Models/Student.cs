namespace ConsoleAppTask.Models;

public class Student:BaseModel
{
    public string Name { get; set; }
    public string SurName { get; set; }
    public static int _count = 0;

    public Student(string name, string surname)
    {
        Id = ++_count;
        Name = name;
        SurName = surname;
    }
    public override string ToString()
    {
        return $"{Id}. {Name} {SurName}";
    }
}
