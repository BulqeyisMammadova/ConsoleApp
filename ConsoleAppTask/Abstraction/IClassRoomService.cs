using ConsoleAppTask.Models;

namespace ConsoleAppTask.Abstraction;

public interface IClassRoomService
{
    void CreateClassRoom(ClassRoom classRoom);
    void AddStudent(int classId, Student student);
    List<Student> GetAllStudents();
    List<Student> GetStudentsByClass(int classId);
    void DeleteStudent(int studentId);
    List<ClassRoom> GetAllClassRooms();

}


