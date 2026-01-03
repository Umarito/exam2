using Domain;
using Npgsql;
using Dapper;
namespace Infrastructure;

public class TeacherService(ApplicationDB_ context) : ITeacherService
{
    public void AddTeacher(Teacher teacher)
    {
        var query="insert into teachers(teacher_full_name,teacher_code,gender,dob,email,phone,join_date,working_days) values(@name,@code,@gender,@dob,@email,@phone,@j_d,@work)";
        using var conn=context.Connection();
        conn.Execute(query,new{name=teacher.FullName,code=teacher.TeacherCode,gender=teacher.Gender,dob=teacher.DOB,email=teacher.Email,phone=teacher.Phone,j_d=teacher.JoinDate,work = teacher.WorkingDays});
    }
    public string? UpdateTeacher(int id,int work)
    {
        var query="update teachers set working_days = @wo where teacher_id=@id";
        using var conn=context.Connection();
        var res=conn.Execute(query,new{wo = work,id=id});
        return res==0?"Can't update teacher":"Teacher was updated successfully";
    }
    public string? DeleteTeacher(int id)
    {
        var query="delete from teachers where teacher_id=@id";
        using var conn=context.Connection();
        var res=conn.Execute(query,new{id=id});
        return res==0?"Can't delete teacher":"Teacher was deleted successfully";
    }
    public List<Teacher> GetAllTeachers()
    {
        var query="select * from teachers";
        using var conn=context.Connection();
        var res=conn.Query<Teacher>(query);
        return res.ToList();
    }
    public Teacher? GetTeacherById(int id)
    {
        var query="select * from teachers where teacher_id=@id";
        using var conn=context.Connection();
        var res=conn.QueryFirstOrDefault<Teacher>(query,new{id=id});
        return res;
    }
}
