using ConsoleAppTask.Exception;
using ConsoleAppTask.Helper;

namespace ConsoleAppTask.Models;

public class ClassRoom:BaseModel
{
    public string Name { get; set; }
    public Types Type { get; set; }

    public static int _count = 0;

    public List<Student> Students = new();

    public ClassRoom(string name, Types type)
    {
        Id = ++_count;
        Name = name;
        Type = type;
    }


    public void AddStudent(Student student)
    {
        if ((Type == Types.Backend && Students.Count > 20) || (Type == Types.Frontend && Students.Count > 15)) throw new ClassRoomException("This class is fulled.");
        bool exist = Students.Any(x=> x.Id == student.Id);
        if (exist) throw new AlreadyException("This students is already.");
        Students.Add(student);
        Console.WriteLine("Added succeesfully.");
    }


    public void Delete(int id)
    {
        Student? student = Students.FirstOrDefault(x => x.Id == id);
        if (student is null) throw new NotFoundException("This students not found");
        Students.Remove(student);
        
    }

    public Student FindById(int id)
    {
        Student? student = Students.FirstOrDefault(x=> x.Id == id);
        if (student is null) throw new NotFoundException("This class not found");
        return student;
    }

    public override string ToString()
    {
        return $"ID: {Id} | Name: {Name} | Type: {Type} | Students: {Students.Count}";
    }











}
