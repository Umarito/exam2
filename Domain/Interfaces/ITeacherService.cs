namespace Domain;
public interface ITeacherService
{
    public void AddTeacher(Teacher teacher);
    public string? UpdateTeacher(int id,int work);
    public string? DeleteTeacher(int id);
    public List<Teacher> GetAllTeachers();
    public Teacher? GetTeacherById(int id);
}