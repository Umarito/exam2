using Domain;
using Npgsql;
using Dapper;
namespace Infrastructure;
public class Class_StudentService(ApplicationDB_ context):IClassStudent
{
    public void AddClassStudent(ClassStudent classStudent)
    {
        var query = "insert into class_students(class_id,student_id) values(@cId,@sId)";
        using var conn = context.Connection();
        conn.Execute(query,new{cId = classStudent.ClassId,sId = classStudent.StudentId});
    }
    public string? UpdateClassStudent(int id,int cId)
    {
        var query = "update class_students set class_id = @cId where class_student_id = @id ";
        using var conn = context.Connection();
        var res = conn.Execute(query,new{cId = cId,id=id});
        return res==0?"Can't update class student":"Class Student was updated successfully";
    }
    public string? DeleteClassStudent(int id)
    {
        var query = "delete from class_students where class_student_id = @id ";
        using var conn = context.Connection();
        var res = conn.Execute(query,new{id=id});
        return res==0?"Can't delete class student":"Class Student was deleted successfully";
    }
    public List<ClassStudent> GetAllClassStudents()
    {
        var query = "select * from class_students";
        using var conn = context.Connection();
        var res = conn.Query<ClassStudent>(query);
        return res.ToList();
    }
    public ClassStudent? GetClassStudentById(int id)
    {        
        var query = "select * from class_students where id = @id";
        using var conn = context.Connection();
        var res = conn.QueryFirstOrDefault<ClassStudent>(query,new{id=id});
        return res;
    }
}