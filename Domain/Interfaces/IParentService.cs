namespace Domain;
public interface IParentService
{
    public void AddParent(Parent parent);
    public string? UpdateParent(int id,string? phone);
    public string? DeleteParent(int id);
    public List<Parent> GetAllParents();
    public Parent? GetParentById(int id);
}