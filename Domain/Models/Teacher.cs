namespace Domain;
public class Teacher:BaseEntity
{
    public string? TeacherCode{get;set;}
    public string? FullName{get;set;}
    public string? Gender{get;set;}
    public DateTime DOB{get;set;}
    public string? Email{get;set;}
    public string? Phone{get;set;}
    public bool IsActive{get;set;}
    public DateTime JoinDate{get;set;}
    public int WorkingDays{get;set;}
}