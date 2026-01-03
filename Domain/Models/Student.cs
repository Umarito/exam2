namespace Domain;
public class Student : BaseEntity
{
    public string? StudentCode{get;set;}
    public string? FullName{get;set;}
    public string? Gender{get;set;}
    public DateTime DOB{get;set;}
    public string? Email{get;set;}
    public string? Phone{get;set;}
    public int SchoolId{get;set;}
    public int Stage{get;set;}
    public string? Section{get;set;}
    public bool IsActive{get;set;}
    public DateTime JoinDate{get;set;}
}