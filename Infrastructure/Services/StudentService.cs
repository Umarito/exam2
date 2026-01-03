using Domain;
using Npgsql;
using Dapper;
namespace Infrastructure;

public class StudentService(ApplicationDB_ context) : IStudentService
{
    public void AddStudent(Student student)
    {
        var query = "insert into students(student_full_name,student_code,gender,dob,email,phone,school_id,stage,section,join_date) values(@name,@code,@gender,@dob,@email,@phone,@s_id,@stage,@section,@j_d)";
        using var conn = context.Connection();
        conn.Execute(query, new{name = student.FullName,code = student.StudentCode,gender = student.Gender,dob = student.DOB,email = student.Email,phone = student.Phone,s_id = student.SchoolId,stage = student.Stage,section = student.Section,j_d = student.JoinDate});
    }
    public string? UpdateStudent(int id, int SId)
    {
        var query = "update students set school_id = @sId where student_id = @id";
        using var conn = context.Connection();
        var res = conn.Execute(query, new { sId = SId, id = id });
        return res == 0? "Can't update student": "Student was updated successfully";
    }
    public string? DeleteStudent(int id)
    {
        var query = "delete from students where student_id = @id";
        using var conn = context.Connection();
        var res = conn.Execute(query, new { id = id });
        return res == 0? "Can't delete student": "Student was deleted successfully";
    }
    public List<Student> GetAllStudents()
    {
        var query = "select * from students";
        using var conn = context.Connection();
        var res = conn.Query<Student>(query);
        return res.ToList();
    }
    public Student? GetStudentById(int id)
    {
        var query = "select * from students where student_id = @id";
        using var conn = context.Connection();
        var res = conn.QueryFirstOrDefault<Student>(query, new { id = id });
        return res;
    }
}
