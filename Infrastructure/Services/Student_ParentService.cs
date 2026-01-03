using Domain;
using Npgsql;
using Dapper;

namespace Infrastructure;

public class StudentParentService(ApplicationDB_ context) : IStudentParentService
{
    public void AddStudentParent(StudentParent student_parent)
    {
        var query = "insert into student_parents(name, subject_id, classroom_id, teacher_id, section) values(@name, @sId, @cId, @tId, @section)";
        using var conn = context.Connection();
        conn.Execute(query, new{});
    }
    public string? UpdateStudentParent(int id, int tId)
    {
        var query = "update student_parents set teacher_id = @tId where student_parent_id = @id";
        using var conn = context.Connection();
        var res = conn.Execute(query, new { tId = tId, id = id });
        return res == 0? "Can't update student_parent": "StudentParent was updated successfully";
    }
    public string? DeleteStudentParent(int id)
    {
        var query = "delete from student_parents where student_parent_id = @id";
        using var conn = context.Connection();
        var res = conn.Execute(query, new { id = id });
        return res == 0? "Can't delete student_parent": "StudentParent was deleted successfully";
    }
    public List<StudentParent> GetAllStudentParents()
    {
        var query = "select * from student_parents";
        using var conn = context.Connection();
        var res = conn.Query<StudentParent>(query);
        return res.ToList();
    }
    public StudentParent? GetStudentParentById(int id)
    {
        var query = "select * from student_parents where student_parent_id = @id";
        using var conn = context.Connection();
        var res = conn.QueryFirstOrDefault<StudentParent>(query, new { id = id });
        return res;
    }
}
