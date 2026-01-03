namespace Domain;
public interface ISubjectService
{
    public void AddSubject(Subject subject);
    public string? UpdateSubject(int id,int term);
    public string? DeleteSubject(int id);
    public List<Subject> GetAllSubjects();
    public Subject? GetSubjectById(int id);
}