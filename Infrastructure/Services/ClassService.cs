using Domain;
using Npgsql;
using Dapper;
namespace Infrastructure;
public class ClassService(ApplicationDB_ context):IClassService
{
    public void AddClass(Class clas)
    {
        var query = "insert into classes(name,subject_id,classroom_id,teacher_id,section) values(@name,@sId,@cId,@tId,@section)";
        using var conn = context.Connection();
        conn.Execute(query,new{name = clas.Name,sId = clas.SubjectId,cId=clas.ClassroomId,tId=clas.TeacherId,section = clas.Section});
    }
    public string? UpdateClass(int id,int tId)
    {
        var query = "update classes set teacher_id = @tId where class_id = @id ";
        using var conn = context.Connection();
        var res = conn.Execute(query,new{tId = tId,id=id});
        return res==0?"Can't update class":"Class was updated successfully";
    }
    public string? DeleteClass(int id)
    {
        var query = "delete from classes where class_id = @id ";
        using var conn = context.Connection();
        var res = conn.Execute(query,new{id=id});
        return res==0?"Can't delete class":"Class was deleted successfully";
    }
    public List<Class> GetAllClasses()
    {
        var query = "select * from classes";
        using var conn = context.Connection();
        var res = conn.Query<Class>(query);
        return res.ToList();
    }
    public Class? GetClassById(int id)
    {        
        var query = "select * from classes where id = @id";
        using var conn = context.Connection();
        var res = conn.QueryFirstOrDefault<Class>(query,new{id=id});
        return res;
    }
}