namespace Domain;
public interface IStudentService
{
    public void AddStudent(Student student);
    public string? UpdateStudent(int id, int SId);
    public string? DeleteStudent(int id);
    public List<Student> GetAllStudents();
    public Student? GetStudentById(int id);
}