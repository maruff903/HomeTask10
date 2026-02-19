using Domain.Modelse;

namespace Infrastructure.Service;

public class StudentService
{
    private List<Student> students = [];

    public List<Student> GetStudents()
    {
        return students;
    }
    public void AddStudent(Student student)
    {
        students.Add(student);
    }
    public void Update(Student student)
    {
        foreach (var item in students)
        {
            if (item.Id == student.Id)
            {
                item.FirstName = student.FirstName;
                item.LastName = student.LastName;
                item.BirthDate = student.BirthDate;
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


