
using ConsoleAppTask.Abstraction;
using ConsoleAppTask.Exception;
using ConsoleAppTask.Models;
using Newtonsoft.Json;

namespace ConsoleAppTask.Service;

public class ClassRoomService : IClassRoomService
{
    private readonly string _path;
    public ClassRoomService()
    {
        _path = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "Datas", "classData.json");
    }



    //Create 1
    public void CreateClassRoom(ClassRoom classRoom)
    {
        var allClassRoom = GetAllClassRooms();
        bool isExist = allClassRoom.Any(x=> x.Id == classRoom.Id);
        if (isExist) throw new AlreadyException("This class is alredy.");
        allClassRoom.Add(classRoom);
        string json = JsonConvert.SerializeObject(allClassRoom);
        using(StreamWriter writer = new(_path))
        {
            writer.WriteLine(json);
        }
        Console.WriteLine("Classroom is creating");
    }

    //Add 2
    public void AddStudent(int classId, Student student)
    {
        var allClassRoom = GetAllClassRooms();
        var existClass = allClassRoom.FirstOrDefault(x=> x.Id == classId);
        if (existClass is null) throw new NotFoundException("This class is not found.");
        existClass.AddStudent(student);
        string json = JsonConvert.SerializeObject(allClassRoom);
        using StreamWriter writer = new(_path);
        writer.WriteLine(json);
    }

   


    public List<ClassRoom> GetAllClassRooms()
    {
        string json;
        using(StreamReader reader = new(_path))
        {
            json = reader.ReadToEnd();
        }
        List<ClassRoom> classRooms = JsonConvert.DeserializeObject<List<ClassRoom>>(json) ?? new();
        return classRooms;
    }


    //All 3
    public List<Student> GetAllStudents()
    {
        var allClass = GetAllClassRooms();
        List<Student> allStudents = new();
        foreach (var classRoom in allClass)
        {
            foreach (var student in classRoom.Students)
            {
                allStudents.Add(student);
            }
        }
        return allStudents;

    }


    //4 ByID
    public List<Student> GetStudentsByClass(int classId)
    {
        var allClass = GetAllClassRooms();
        var existClass = allClass.FirstOrDefault(x=> x.Id == classId);
        if (existClass is null) throw new NotFoundException("This class is not found");
        return existClass.Students;
    }

    



    //Delete  5
    public void DeleteStudent(int studentId)
    {
        var allClass = GetAllClassRooms();
        bool deleted = false;
        foreach (var classRoom in allClass)
        {
            var existStudent = classRoom.Students.FirstOrDefault(x => x.Id == studentId);
            if (existStudent is not null)
            {
                classRoom.Delete(studentId); 
                deleted = true;
                break; 
            }
        }
        if (!deleted) throw new NotFoundException("This students not found");
        string json = JsonConvert.SerializeObject(allClass, Formatting.Indented);
        using(StreamWriter writer = new(_path))
        {
            writer.Write(json);
        }
        Console.WriteLine("Deleting students successsfully.");
       

    }

    

}
