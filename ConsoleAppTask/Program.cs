using ConsoleAppTask.Abstraction;
using ConsoleAppTask.Exception;
using ConsoleAppTask.Helper;
using ConsoleAppTask.Models;
using ConsoleAppTask.Service;

namespace ConsoleAppTask;

internal class Program
{
    static void Main(string[] args)
    {
        
        IClassRoomService service = new ClassRoomService();
        var allClassRoom = service.GetAllClassRooms();
        var lastClassRoom = allClassRoom.OrderBy(x => x.Id).Last();
        if (lastClassRoom is not null) ClassRoom._count = lastClassRoom.Id;

        var allStudentsId = service.GetAllStudents();
        var lastStudent = allStudentsId.OrderBy(x => x.Id).Last();
        if (lastStudent is not null) Student._count = lastStudent.Id;

        while (true)
        {
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Create ClassRoom");
            Console.WriteLine("2. Create Student");
            Console.WriteLine("3. Show All Students");
            Console.WriteLine("4. Choise by class in show student");
            Console.WriteLine("5. Delete Student");
            Console.WriteLine("0. Exit");
            Console.Write("Choice: ");
            int choice =int.Parse( Console.ReadLine());
            switch(choice)
            {
                case 1:
                    
                    Console.WriteLine("Pls,enter ClassName(2 upperLetter and 3 digit)");
                    string clsName = Console.ReadLine();
                    while (!clsName.CheckClassName())
                    {
                        Console.WriteLine("Please, enter correct ClassName:");
                       clsName = Console.ReadLine();
                    }
                    Console.WriteLine("Pls,enter class type 1-BackEnd 2-FrontEnd: ");

                    int typeChoice = int.Parse(Console.ReadLine());
                    Types type = (Types)typeChoice;
                    try
                    {
                        service.CreateClassRoom(new Models.ClassRoom(clsName, type));
                    }
                    catch (AlreadyException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 2:
                    Console.WriteLine("Pls, enter student name:");
                    string stuName = Console.ReadLine();
                    while (!stuName.CheckName())
                    {
                        Console.WriteLine("Please, enter correct Name:");
                        stuName = Console.ReadLine();

                    }
                    Console.WriteLine("Pls,enter surname");
                    string stuSurname = Console.ReadLine();
                    while (!stuSurname.CheckSurName())
                    {
                        Console.WriteLine("Please, enter correct Surname:");
                        stuSurname = Console.ReadLine();
                    }
                    Console.WriteLine("Enter ClassId");
                    int clsId = int.Parse(Console.ReadLine());
                    try
                    {
                        service.AddStudent(clsId, new Models.Student(stuName, stuSurname));
                    }catch(NotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 3:
                    var allStudents = service.GetAllStudents();

                    if (allStudents.Count == 0)
                    {
                        Console.WriteLine("Don't have Students");
                    }
                    else
                    {
                        foreach (var s in allStudents)
                        {
                            Console.WriteLine(s.ToString());
                        }
                    }
                    break;
                case 4:
                    Console.WriteLine("Enter ClassId:");
                    int clsIdChoice = int.Parse(Console.ReadLine());
                    try
                    {
                        var cls = service.GetAllClassRooms().FirstOrDefault(x => x.Id == clsIdChoice);
                        if (cls == null)
                        {
                            Console.WriteLine("Don't found class!");
                            break;
                        }
                        foreach (var s in cls.Students)
                            Console.WriteLine(s.ToString());
                    }
                    catch (NotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 5:
                    Console.WriteLine("Enter StudentId:");
                    int stuID = int.Parse(Console.ReadLine());
                    try
                    {
                        service.DeleteStudent(stuID);
                    }
                    catch (NotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 0:
                    Console.WriteLine("Exit");
                    return;
                default:
                    Console.WriteLine("Wrong menu:");
                    break;



            }
        }
    }
}
