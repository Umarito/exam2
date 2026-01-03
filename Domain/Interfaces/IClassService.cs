namespace Domain;
public interface IClassService
{
    public void AddClass(Class clas);
    public string? UpdateClass(int id,int tId);
    public string? DeleteClass(int id);
    public List<Class> GetAllClasses();
    public Class? GetClassById(int id);
}