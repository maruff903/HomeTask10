
using Domain.Modelse;
using Infrastructure.Service;


var stService = new StudentService();

var st1 = new Student
{
    Id = 1,
    FirstName = "Test1",
    LastName = "Testov1",
    Address = "somoni",
    BirthDate = new DateTime(2001, 2, 24)
};

var st2 = new Student
{
    Id = 2,
    FirstName = "Test2",
    LastName = "Testov2",
    Address = "shohmansur",
    BirthDate = new DateTime(2004, 1, 1)
};

stService.AddStudent(st1);
stService.AddStudent(st2);

foreach (var item in stService.GetStudents())
{
    System.Console.WriteLine($"{item.Id}\t{item.FirstName}\t{item.LastName}");
}

System.Console.WriteLine("======================================================");

var updatedStudent = new Student
{
    Id = 2,
    FirstName = "Test3",
    LastName = "Testov3",
    Address = "Firdavsi",
    BirthDate = new DateTime(2004, 1, 1)
};

stService.Update(updatedStudent);

foreach (var item in stService.GetStudents())
{
    System.Console.WriteLine($"{item.Id}\t{item.FirstName}\t{item.LastName}");
}

System.Console.WriteLine("======================================================");

stService.Delete(2);

foreach (var item in stService.GetStudents())
{
    System.Console.WriteLine($"{item.Id}\t{item.FirstName}\t{item.LastName}");
}