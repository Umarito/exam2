namespace Domain;
public interface IStudentParentService
{
    public void AddStudentParent(StudentParent student_parent);
    public string? UpdateStudentParent(int id, int tId);
    public string? DeleteStudentParent(int id);
    public List<StudentParent> GetAllStudentParents();
    public StudentParent? GetStudentParentById(int id);
}