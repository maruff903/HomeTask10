using Domain.Modelse;

namespace Infrastructure.Service;

public class TeacherService
{
    private List<Teacher> teachers = [];

    public List<Teacher> GetTeachers()
    {
        return teachers;
    }
    public void AddTeachers(Teacher teacher)
    {
        teachers.Add(teacher);
    }
    public void Update(Teacher teacher)
    {
        foreach (var item in teachers)
        {
            if (item.Id == teacher.Id)
            {
                item.FirstName = teacher.FirstName;
                item.LastName = teacher.LastName;
                item.Position = teacher.Position;
                item.ExperienceAmount = teacher.ExperienceAmount;
                return;

            }
        }

    }
    public void Delete(int id)
    {
        foreach (var item in teachers)
        {
            if (item.Id == id)
            {
                teachers.Remove(item);
                return;
            }
        }
    }
}
