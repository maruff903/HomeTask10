
using Domain.Modelse;
using Infrastructure.Services;

var stService = new StudentServices();

var st1 = new Student
{
    Id = 1,
    FirstName = "Test1",
    LastName = "Testov1",
    Phone = "00100202",
    BirthDate = new DateTime(2001, 2, 24)
};

var st2 = new Student
{
    Id = 2,
    FirstName = "Test2",
    LastName = "Testov2",
    Phone = "00103231",
    BirthDate = new DateTime(2004, 1, 1)
};

stService.Create(st1);
stService.Create(st2);

foreach (var item in stService.GetAll())
{
    System.Console.WriteLine($"{item.Id}\t{item.FirstName}\t{item.LastName}");
}

System.Console.WriteLine("======================================================");

var updatedStudent = new Student
{
    Id = 2,
    FirstName = "Test3",
    LastName = "Testov3",
    Phone = "00103231",
    BirthDate = new DateTime(2004, 1, 1)
};

stService.Update(updatedStudent);

foreach (var item in stService.GetAll())
{
    System.Console.WriteLine($"{item.Id}\t{item.FirstName}\t{item.LastName}");
}

System.Console.WriteLine("======================================================");

stService.Delete(2);

foreach (var item in stService.GetAll())
{
    System.Console.WriteLine($"{item.Id}\t{item.FirstName}\t{item.LastName}");
}
