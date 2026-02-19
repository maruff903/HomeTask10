using Domain.Modelse;

namespace Infrastructure.Services;

public class StudentServices
{
    private List<Student> students = [];

    public void Create(Student student)
    {
        students.Add(student);
    }

    public List<Student> GetAll()
    {
        return students;
    }
    public void Update(Student student)
    {
        foreach (var item in students)
        {
            if (item.Id == student.Id)
            {
                item.FirstName = student.FirstName;
                item.LastName = student.LastName;
                item.Phone = student.Phone;
                item.BirthDate = student.BirthDate;
                return;
            }
        }
    }
    public void Delete(int id)
    {
        foreach (var item in students)
        {
            if (item.Id == id)
            {
                students.Remove(item);
                return;
            }
        }
    }
}
