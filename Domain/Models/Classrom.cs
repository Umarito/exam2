namespace Domain;
public class Classroom : BaseEntity
{
    public int Capacity{get;set;}
    public string? RoomType{get;set;}
    public string? Description{get;set;}
}