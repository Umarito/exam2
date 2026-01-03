namespace Domain;
public class Class : BaseEntity
{
    public string? Name{get;set;}
    public int SubjectId{get;set;}
    public int ClassroomId{get;set;}
    public int TeacherId{get;set;}
    public string? Section{get;set;}
}