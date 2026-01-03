namespace Domain;
public interface IClassStudent
{
    public void AddClassStudent(ClassStudent classStudent);
    public string? UpdateClassStudent(int id,int cId);
    public string? DeleteClassStudent(int id);
    public List<ClassStudent> GetAllClassStudents();    
    public ClassStudent? GetClassStudentById(int id);
}