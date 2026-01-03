namespace Domain;
public interface IClassroomService
{
    public void AddClassroom(Classroom classroom);
    public string? UpdateClassroom(int id,string? des);
    public string? DeleteClassroom(int id);
    public List<Classroom> GetAllClassrooms();
    public Classroom? GetClassroomById(int id);
}