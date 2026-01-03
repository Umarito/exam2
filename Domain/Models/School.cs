namespace Domain;
public class School : BaseEntity
{
    public string? Title{get;set;}
    public int LevelCount{get;set;}
    public bool IsActive{get;set;}
}