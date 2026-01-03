namespace Domain;
public class Subject : BaseEntity
{
    public string? Title{get;set;}
    public int SchoolId{get;set;}
    public int Stage{get;set;}
    public int Term{get;set;}
    public int CarryMark{get;set;}
}